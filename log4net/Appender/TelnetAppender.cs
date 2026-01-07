using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200004C RID: 76
	public class TelnetAppender : AppenderSkeleton
	{
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00005784 File Offset: 0x00004784
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000578C File Offset: 0x0000478C
		public int Port
		{
			get
			{
				return this.m_listeningPort;
			}
			set
			{
				if (value < 0 || value > 65535)
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified for Port is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_listeningPort = value;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00005808 File Offset: 0x00004808
		protected override void OnClose()
		{
			base.OnClose();
			if (this.m_handler != null)
			{
				this.m_handler.Dispose();
				this.m_handler = null;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000582A File Offset: 0x0000482A
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00005830 File Offset: 0x00004830
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			try
			{
				LogLog.Debug("TelnetAppender: Creating SocketHandler to listen on port [" + this.m_listeningPort + "]");
				this.m_handler = new TelnetAppender.SocketHandler(this.m_listeningPort);
			}
			catch (Exception exception)
			{
				LogLog.Error("TelnetAppender: Failed to create SocketHandler", exception);
				throw;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00005894 File Offset: 0x00004894
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_handler != null && this.m_handler.HasConnections)
			{
				this.m_handler.Send(base.RenderLoggingEvent(loggingEvent));
			}
		}

		// Token: 0x04000082 RID: 130
		private TelnetAppender.SocketHandler m_handler;

		// Token: 0x04000083 RID: 131
		private int m_listeningPort = 23;

		// Token: 0x0200004D RID: 77
		protected class SocketHandler : IDisposable
		{
			// Token: 0x060001E7 RID: 487 RVA: 0x000058C0 File Offset: 0x000048C0
			public SocketHandler(int port)
			{
				this.m_serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				this.m_serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));
				this.m_serverSocket.Listen(5);
				this.m_serverSocket.BeginAccept(new AsyncCallback(this.OnConnect), null);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x00005928 File Offset: 0x00004928
			public void Send(string message)
			{
				ArrayList clients = this.m_clients;
				foreach (object obj in clients)
				{
					TelnetAppender.SocketHandler.SocketClient socketClient = (TelnetAppender.SocketHandler.SocketClient)obj;
					try
					{
						socketClient.Send(message);
					}
					catch (Exception)
					{
						socketClient.Dispose();
						this.RemoveClient(socketClient);
					}
				}
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x000059A4 File Offset: 0x000049A4
			private void AddClient(TelnetAppender.SocketHandler.SocketClient client)
			{
				lock (this)
				{
					ArrayList arrayList = (ArrayList)this.m_clients.Clone();
					arrayList.Add(client);
					this.m_clients = arrayList;
				}
			}

			// Token: 0x060001EA RID: 490 RVA: 0x000059F4 File Offset: 0x000049F4
			private void RemoveClient(TelnetAppender.SocketHandler.SocketClient client)
			{
				lock (this)
				{
					ArrayList arrayList = (ArrayList)this.m_clients.Clone();
					arrayList.Remove(client);
					this.m_clients = arrayList;
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001EB RID: 491 RVA: 0x00005A44 File Offset: 0x00004A44
			public bool HasConnections
			{
				get
				{
					ArrayList clients = this.m_clients;
					return clients != null && clients.Count > 0;
				}
			}

			// Token: 0x060001EC RID: 492 RVA: 0x00005A68 File Offset: 0x00004A68
			private void OnConnect(IAsyncResult asyncResult)
			{
				try
				{
					Socket socket = this.m_serverSocket.EndAccept(asyncResult);
					LogLog.Debug("TelnetAppender: Accepting connection from [" + socket.RemoteEndPoint.ToString() + "]");
					TelnetAppender.SocketHandler.SocketClient socketClient = new TelnetAppender.SocketHandler.SocketClient(socket);
					int count = this.m_clients.Count;
					if (count < 20)
					{
						try
						{
							socketClient.Send("TelnetAppender v1.0 (" + (count + 1) + " active connections)\r\n\r\n");
							this.AddClient(socketClient);
							goto IL_84;
						}
						catch
						{
							socketClient.Dispose();
							goto IL_84;
						}
					}
					socketClient.Send("Sorry - Too many connections.\r\n");
					socketClient.Dispose();
					IL_84:;
				}
				catch
				{
				}
				finally
				{
					if (this.m_serverSocket != null)
					{
						this.m_serverSocket.BeginAccept(new AsyncCallback(this.OnConnect), null);
					}
				}
			}

			// Token: 0x060001ED RID: 493 RVA: 0x00005B4C File Offset: 0x00004B4C
			public void Dispose()
			{
				ArrayList clients = this.m_clients;
				foreach (object obj in clients)
				{
					TelnetAppender.SocketHandler.SocketClient socketClient = (TelnetAppender.SocketHandler.SocketClient)obj;
					socketClient.Dispose();
				}
				this.m_clients.Clear();
				Socket serverSocket = this.m_serverSocket;
				this.m_serverSocket = null;
				try
				{
					serverSocket.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				try
				{
					serverSocket.Close();
				}
				catch
				{
				}
			}

			// Token: 0x04000084 RID: 132
			private const int MAX_CONNECTIONS = 20;

			// Token: 0x04000085 RID: 133
			private Socket m_serverSocket;

			// Token: 0x04000086 RID: 134
			private ArrayList m_clients = new ArrayList();

			// Token: 0x0200004E RID: 78
			protected class SocketClient : IDisposable
			{
				// Token: 0x060001EE RID: 494 RVA: 0x00005BF4 File Offset: 0x00004BF4
				public SocketClient(Socket socket)
				{
					this.m_socket = socket;
					try
					{
						this.m_writer = new StreamWriter(new NetworkStream(socket));
					}
					catch
					{
						this.Dispose();
						throw;
					}
				}

				// Token: 0x060001EF RID: 495 RVA: 0x00005C3C File Offset: 0x00004C3C
				public void Send(string message)
				{
					this.m_writer.Write(message);
					this.m_writer.Flush();
				}

				// Token: 0x060001F0 RID: 496 RVA: 0x00005C58 File Offset: 0x00004C58
				public void Dispose()
				{
					try
					{
						if (this.m_writer != null)
						{
							this.m_writer.Close();
							this.m_writer = null;
						}
					}
					catch
					{
					}
					if (this.m_socket != null)
					{
						try
						{
							this.m_socket.Shutdown(SocketShutdown.Both);
						}
						catch
						{
						}
						try
						{
							this.m_socket.Close();
						}
						catch
						{
						}
						this.m_socket = null;
					}
				}

				// Token: 0x04000087 RID: 135
				private Socket m_socket;

				// Token: 0x04000088 RID: 136
				private StreamWriter m_writer;
			}
		}
	}
}
