using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using NLog.Common;
using NLog.Internal.NetworkSenders;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages over the network.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/Network_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Network/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Network/Simple/Example.cs" />
	/// <p>
	/// To print the results, use any application that's able to receive messages over
	/// TCP or UDP. <a href="http://m.nu/program/util/netcat/netcat.html">NetCat</a> is
	/// a simple but very powerful command-line tool that can be used for that. This image
	/// demonstrates the NetCat tool receiving log messages from Network target.
	/// </p>
	/// <img src="examples/targets/Screenshots/Network/Output.gif" />
	/// <p>
	/// NOTE: If your receiver application is ever likely to be off-line, don't use TCP protocol
	/// or you'll get TCP timeouts and your application will be very slow. 
	/// Either switch to UDP transport or use <a href="target.AsyncWrapper.html">AsyncWrapper</a> target
	/// so that your application threads will not be blocked by the timing-out connection attempts.
	/// </p>
	/// <p>
	/// There are two specialized versions of the Network target: <a href="target.Chainsaw.html">Chainsaw</a>
	/// and <a href="target.NLogViewer.html">NLogViewer</a> which write to instances of Chainsaw log4j viewer
	/// or NLogViewer application respectively.
	/// </p>
	/// </example>
	// Token: 0x020000FB RID: 251
	[Target("Network")]
	public class NetworkTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NetworkTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x060007A0 RID: 1952 RVA: 0x00014F4C File Offset: 0x0001314C
		public NetworkTarget()
		{
			this.SenderFactory = NetworkSenderFactory.Default;
			this.Encoding = Encoding.UTF8;
			this.OnOverflow = NetworkTargetOverflowAction.Split;
			this.KeepConnection = true;
			this.MaxMessageSize = 65000;
			this.ConnectionCacheSize = 5;
		}

		/// <summary>
		/// Gets or sets the network address.
		/// </summary>
		/// <remarks>
		/// The network address can be:
		/// <ul>
		/// <li>tcp://host:port - TCP (auto select IPv4/IPv6) (not supported on Windows Phone 7.0)</li>
		/// <li>tcp4://host:port - force TCP/IPv4 (not supported on Windows Phone 7.0)</li>
		/// <li>tcp6://host:port - force TCP/IPv6 (not supported on Windows Phone 7.0)</li>
		/// <li>udp://host:port - UDP (auto select IPv4/IPv6, not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>udp4://host:port - force UDP/IPv4 (not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>udp6://host:port - force UDP/IPv6  (not supported on Silverlight and on Windows Phone 7.0)</li>
		/// <li>http://host:port/pageName - HTTP using POST verb</li>
		/// <li>https://host:port/pageName - HTTPS using POST verb</li>
		/// </ul>
		/// For SOAP-based webservice support over HTTP use WebService target.
		/// </remarks>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00014FAB File Offset: 0x000131AB
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00014FB3 File Offset: 0x000131B3
		public Layout Address { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to keep connection open whenever possible.
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00014FBC File Offset: 0x000131BC
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00014FC4 File Offset: 0x000131C4
		[DefaultValue(true)]
		public bool KeepConnection { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to append newline at the end of log message.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00014FCD File Offset: 0x000131CD
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00014FD5 File Offset: 0x000131D5
		[DefaultValue(false)]
		public bool NewLine { get; set; }

		/// <summary>
		/// Gets or sets the maximum message size in bytes.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00014FDE File Offset: 0x000131DE
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00014FE6 File Offset: 0x000131E6
		[DefaultValue(65000)]
		public int MaxMessageSize { get; set; }

		/// <summary>
		/// Gets or sets the size of the connection cache (number of connections which are kept alive).
		/// </summary>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00014FEF File Offset: 0x000131EF
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00014FF7 File Offset: 0x000131F7
		[DefaultValue(5)]
		public int ConnectionCacheSize { get; set; }

		/// <summary>
		/// Gets or sets the action that should be taken if the message is larger than
		/// maxMessageSize.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00015000 File Offset: 0x00013200
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00015008 File Offset: 0x00013208
		public NetworkTargetOverflowAction OnOverflow { get; set; }

		/// <summary>
		/// Gets or sets the encoding to be used.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00015011 File Offset: 0x00013211
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00015019 File Offset: 0x00013219
		[DefaultValue("utf-8")]
		public Encoding Encoding { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00015022 File Offset: 0x00013222
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x0001502A File Offset: 0x0001322A
		internal INetworkSenderFactory SenderFactory { get; set; }

		/// <summary>
		/// Flush any pending log messages asynchronously (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x060007B1 RID: 1969 RVA: 0x00015058 File Offset: 0x00013258
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			int remainingCount = 0;
			AsyncContinuation continuation = delegate(Exception ex)
			{
				if (Interlocked.Decrement(ref remainingCount) == 0)
				{
					asyncContinuation(null);
				}
			};
			lock (this.openNetworkSenders)
			{
				remainingCount = this.openNetworkSenders.Count;
				if (remainingCount == 0)
				{
					asyncContinuation(null);
				}
				else
				{
					foreach (NetworkSender networkSender in this.openNetworkSenders)
					{
						networkSender.FlushAsync(continuation);
					}
				}
			}
		}

		/// <summary>
		/// Closes the target.
		/// </summary>
		// Token: 0x060007B2 RID: 1970 RVA: 0x0001511C File Offset: 0x0001331C
		protected override void CloseTarget()
		{
			base.CloseTarget();
			lock (this.openNetworkSenders)
			{
				foreach (NetworkSender networkSender in this.openNetworkSenders)
				{
					networkSender.Close(delegate(Exception ex)
					{
					});
				}
				this.openNetworkSenders.Clear();
			}
		}

		/// <summary>
		/// Sends the 
		/// rendered logging event over the network optionally concatenating it with a newline character.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x060007B3 RID: 1971 RVA: 0x000152DC File Offset: 0x000134DC
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			NetworkTarget.<>c__DisplayClass8 CS$<>8__locals1 = new NetworkTarget.<>c__DisplayClass8();
			CS$<>8__locals1.logEvent = logEvent;
			CS$<>8__locals1.<>4__this = this;
			string text = this.Address.Render(CS$<>8__locals1.logEvent.LogEvent);
			byte[] bytesToWrite = this.GetBytesToWrite(CS$<>8__locals1.logEvent.LogEvent);
			NetworkSender sender;
			if (this.KeepConnection)
			{
				NetworkSender sender = this.GetCachedNetworkSender(text);
				this.ChunkedSend(sender, bytesToWrite, delegate(Exception ex)
				{
					if (ex != null)
					{
						InternalLogger.Error("Error when sending {0}", new object[]
						{
							ex
						});
						CS$<>8__locals1.<>4__this.ReleaseCachedConnection(sender);
					}
					CS$<>8__locals1.logEvent.Continuation(ex);
				});
				return;
			}
			sender = this.SenderFactory.Create(text);
			sender.Initialize();
			lock (this.openNetworkSenders)
			{
				this.openNetworkSenders.Add(sender);
				this.ChunkedSend(sender, bytesToWrite, delegate(Exception ex)
				{
					lock (CS$<>8__locals1.<>4__this.openNetworkSenders)
					{
						CS$<>8__locals1.<>4__this.openNetworkSenders.Remove(sender);
					}
					if (ex != null)
					{
						InternalLogger.Error("Error when sending {0}", new object[]
						{
							ex
						});
					}
					sender.Close(delegate(Exception ex2)
					{
					});
					CS$<>8__locals1.logEvent.Continuation(ex);
				});
			}
		}

		/// <summary>
		/// Gets the bytes to be written.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		/// <returns>Byte array.</returns>
		// Token: 0x060007B4 RID: 1972 RVA: 0x000153F4 File Offset: 0x000135F4
		protected virtual byte[] GetBytesToWrite(LogEventInfo logEvent)
		{
			string s;
			if (this.NewLine)
			{
				s = this.Layout.Render(logEvent) + "\r\n";
			}
			else
			{
				s = this.Layout.Render(logEvent);
			}
			return this.Encoding.GetBytes(s);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0001543C File Offset: 0x0001363C
		private NetworkSender GetCachedNetworkSender(string address)
		{
			NetworkSender result;
			lock (this.currentSenderCache)
			{
				NetworkSender networkSender;
				if (this.currentSenderCache.TryGetValue(address, out networkSender))
				{
					result = networkSender;
				}
				else
				{
					if (this.currentSenderCache.Count >= this.ConnectionCacheSize)
					{
						int num = int.MaxValue;
						NetworkSender networkSender2 = null;
						foreach (KeyValuePair<string, NetworkSender> keyValuePair in this.currentSenderCache)
						{
							if (keyValuePair.Value.LastSendTime < num)
							{
								num = keyValuePair.Value.LastSendTime;
								networkSender2 = keyValuePair.Value;
							}
						}
						if (networkSender2 != null)
						{
							this.ReleaseCachedConnection(networkSender2);
						}
					}
					networkSender = this.SenderFactory.Create(address);
					networkSender.Initialize();
					lock (this.openNetworkSenders)
					{
						this.openNetworkSenders.Add(networkSender);
					}
					this.currentSenderCache.Add(address, networkSender);
					result = networkSender;
				}
			}
			return result;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00015568 File Offset: 0x00013768
		private void ReleaseCachedConnection(NetworkSender sender)
		{
			lock (this.currentSenderCache)
			{
				lock (this.openNetworkSenders)
				{
					if (this.openNetworkSenders.Remove(sender))
					{
						sender.Close(delegate(Exception ex)
						{
						});
					}
				}
				NetworkSender objB;
				if (this.currentSenderCache.TryGetValue(sender.Address, out objB) && object.ReferenceEquals(sender, objB))
				{
					this.currentSenderCache.Remove(sender.Address);
				}
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001573C File Offset: 0x0001393C
		private void ChunkedSend(NetworkSender sender, byte[] buffer, AsyncContinuation continuation)
		{
			int tosend = buffer.Length;
			int pos = 0;
			AsyncContinuation sendNextChunk = null;
			sendNextChunk = delegate(Exception ex)
			{
				if (ex != null)
				{
					continuation(ex);
					return;
				}
				if (tosend <= 0)
				{
					continuation(null);
					return;
				}
				int num = tosend;
				if (num > this.MaxMessageSize)
				{
					if (this.OnOverflow == NetworkTargetOverflowAction.Discard)
					{
						continuation(null);
						return;
					}
					if (this.OnOverflow == NetworkTargetOverflowAction.Error)
					{
						continuation(new OverflowException(string.Concat(new object[]
						{
							"Attempted to send a message larger than MaxMessageSize (",
							this.MaxMessageSize,
							"). Actual size was: ",
							buffer.Length,
							". Adjust OnOverflow and MaxMessageSize parameters accordingly."
						})));
						return;
					}
					num = this.MaxMessageSize;
				}
				int pos = pos;
				tosend -= num;
				pos += num;
				sender.Send(buffer, pos, num, sendNextChunk);
			};
			sendNextChunk(null);
		}

		// Token: 0x04000231 RID: 561
		private Dictionary<string, NetworkSender> currentSenderCache = new Dictionary<string, NetworkSender>();

		// Token: 0x04000232 RID: 562
		private List<NetworkSender> openNetworkSenders = new List<NetworkSender>();
	}
}
