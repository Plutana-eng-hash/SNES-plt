using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using Tmds.MDns;

namespace com.clusterrr.ssh
{
    public class MdnsListener : IListener
    {
        private readonly object sync = new object();
        private readonly List<Device> devices = new List<Device>();
        private readonly ServiceBrowser serviceBrowser;
        private readonly string serviceName;
        private readonly string serviceType;
        private bool disposed;

        public IList<Device> Available
        {
            get
            {
                lock (sync)
                    return devices.Select(CloneDevice).ToList();
            }
        }

        public MdnsListener(string name, string type)
        {
            serviceName = name;
            serviceType = type;
            serviceBrowser = new ServiceBrowser();
            serviceBrowser.ServiceAdded += onServiceAdded;
            serviceBrowser.ServiceChanged += onServiceChanged;
            serviceBrowser.ServiceRemoved += onServiceRemoved;
            serviceBrowser.StartBrowse(type);
            Trace.WriteLine("Started mDNS discovery for " + type + " (" + name + ").");
        }

        public void Cycle()
        {
            // Keep the browser running; new announcements are processed asynchronously.
        }

        public void Dispose()
        {
            lock (sync)
            {
                if (disposed) return;
                disposed = true;
                devices.Clear();
            }

            try
            {
                serviceBrowser.ServiceAdded -= onServiceAdded;
                serviceBrowser.ServiceChanged -= onServiceChanged;
                serviceBrowser.ServiceRemoved -= onServiceRemoved;
                serviceBrowser.StopBrowse();
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Error stopping mDNS discovery: " + ex.Message);
            }
        }

        private static Device CloneDevice(Device source)
        {
            return new Device
            {
                Instance = source.Instance,
                Addresses = source.Addresses == null ? new List<IPAddress>() : source.Addresses.ToList(),
                Port = source.Port,
                UniqueID = source.UniqueID,
                ConsoleType = source.ConsoleType,
                ConsoleRegion = source.ConsoleRegion
            };
        }

        private void debugAnnouncement(string header, ServiceAnnouncement a)
        {
            Trace.WriteLine(header);
            Trace.Indent();
            Trace.WriteLine("Instance: " + a.Instance);
            Trace.WriteLine("Type: " + a.Type);
            Trace.WriteLine("IP: " + string.Join(", ", a.Addresses ?? Array.Empty<IPAddress>()));
            Trace.WriteLine("Port: " + a.Port);
            Trace.WriteLine("Txt: " + string.Join(", ", a.Txt ?? Array.Empty<string>()));
            Trace.Unindent();
        }

        private Device BuildDevice(ServiceAnnouncement announcement)
        {
            var dev = new Device
            {
                Instance = announcement.Instance,
                Addresses = announcement.Addresses == null
                    ? new List<IPAddress>()
                    : announcement.Addresses.Distinct().ToList(),
                Port = announcement.Port
            };

            if (announcement.Txt != null)
            {
                foreach (var txt in announcement.Txt)
                {
                    if (string.IsNullOrWhiteSpace(txt)) continue;
                    int split = txt.IndexOf('=');
                    if (split <= 0) continue;
                    string key = txt.Substring(0, split).Trim();
                    string value = txt.Substring(split + 1).Trim();
                    switch (key)
                    {
                        case "hwid":
                            dev.UniqueID = value.Replace(" ", "").ToUpperInvariant();
                            break;
                        case "type":
                            dev.ConsoleType = value;
                            break;
                        case "region":
                            dev.ConsoleRegion = value;
                            break;
                    }
                }
            }
            return dev;
        }

        private bool IsTarget(ServiceAnnouncement announcement)
        {
            return announcement != null &&
                string.Equals(announcement.Instance, serviceName, StringComparison.OrdinalIgnoreCase);
        }

        private void Upsert(ServiceAnnouncement announcement, string eventName)
        {
            if (!IsTarget(announcement)) return;
            debugAnnouncement(eventName, announcement);
            Device incoming = BuildDevice(announcement);
            if (incoming.Addresses == null || incoming.Addresses.Count == 0 || incoming.Port == 0)
            {
                Trace.WriteLine("Ignoring incomplete mDNS announcement for " + incoming.Instance + ".");
                return;
            }

            lock (sync)
            {
                if (disposed) return;
                int index = devices.FindIndex(existing =>
                    (!string.IsNullOrEmpty(incoming.Instance) &&
                     string.Equals(existing.Instance, incoming.Instance, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(incoming.UniqueID) &&
                     string.Equals(existing.UniqueID, incoming.UniqueID, StringComparison.OrdinalIgnoreCase)) ||
                    (existing.Addresses != null && existing.Addresses.Intersect(incoming.Addresses).Any()));

                if (index >= 0)
                    devices[index] = incoming;
                else
                    devices.Add(incoming);
            }
        }

        private void onServiceAdded(object sender, ServiceAnnouncementEventArgs e)
        {
            Upsert(e.Announcement, "mDNS service added:");
        }

        private void onServiceChanged(object sender, ServiceAnnouncementEventArgs e)
        {
            Upsert(e.Announcement, "mDNS service changed:");
        }

        private void onServiceRemoved(object sender, ServiceAnnouncementEventArgs e)
        {
            if (!IsTarget(e.Announcement)) return;
            debugAnnouncement("mDNS service removed:", e.Announcement);

            lock (sync)
            {
                if (disposed) return;
                Device match = devices.FirstOrDefault(d =>
                    string.Equals(d.Instance, e.Announcement.Instance, StringComparison.OrdinalIgnoreCase) ||
                    (d.Addresses != null && e.Announcement.Addresses != null &&
                     d.Addresses.Intersect(e.Announcement.Addresses).Any()));
                if (match != null)
                    devices.Remove(match);
            }
        }
    }
}