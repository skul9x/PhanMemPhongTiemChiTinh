using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000063 RID: 99
	public class UdpAppender : AppenderSkeleton
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00007A0E File Offset: 0x00006A0E
		// (set) Token: 0x06000294 RID: 660 RVA: 0x00007A16 File Offset: 0x00006A16
		public IPAddress RemoteAddress
		{
			get
			{
				return this.m_remoteAddress;
			}
			set
			{
				this.m_remoteAddress = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00007A1F File Offset: 0x00006A1F
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00007A28 File Offset: 0x00006A28
		public int RemotePort
		{
			get
			{
				return this.m_remotePort;
			}
			set
			{
				if (value < 0 || value > 65535)
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_remotePort = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00007AA4 File Offset: 0x00006AA4
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00007AAC File Offset: 0x00006AAC
		public int LocalPort
		{
			get
			{
				return this.m_localPort;
			}
			set
			{
				if (value != 0 && (value < 0 || value > 65535))
				{
					throw SystemInfo.CreateArgumentOutOfRangeException("value", value, string.Concat(new string[]
					{
						"The value specified is less than ",
						0.ToString(NumberFormatInfo.InvariantInfo),
						" or greater than ",
						65535.ToString(NumberFormatInfo.InvariantInfo),
						"."
					}));
				}
				this.m_localPort = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00007B2B File Offset: 0x00006B2B
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00007B33 File Offset: 0x00006B33
		public Encoding Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00007B3C File Offset: 0x00006B3C
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00007B44 File Offset: 0x00006B44
		protected UdpClient Client
		{
			get
			{
				return this.m_client;
			}
			set
			{
				this.m_client = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00007B4D File Offset: 0x00006B4D
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00007B55 File Offset: 0x00006B55
		protected IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.m_remoteEndPoint;
			}
			set
			{
				this.m_remoteEndPoint = value;
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007B60 File Offset: 0x00006B60
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.RemoteAddress == null)
			{
				throw new ArgumentNullException("The required property 'Address' was not specified.");
			}
			if (this.RemotePort < 0 || this.RemotePort > 65535)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("this.RemotePort", this.RemotePort, string.Concat(new string[]
				{
					"The RemotePort is less than ",
					0.ToString(NumberFormatInfo.InvariantInfo),
					" or greater than ",
					65535.ToString(NumberFormatInfo.InvariantInfo),
					"."
				}));
			}
			if (this.LocalPort != 0 && (this.LocalPort < 0 || this.LocalPort > 65535))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("this.LocalPort", this.LocalPort, string.Concat(new string[]
				{
					"The LocalPort is less than ",
					0.ToString(NumberFormatInfo.InvariantInfo),
					" or greater than ",
					65535.ToString(NumberFormatInfo.InvariantInfo),
					"."
				}));
			}
			this.RemoteEndPoint = new IPEndPoint(this.RemoteAddress, this.RemotePort);
			this.InitializeClientConnection();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00007C9C File Offset: 0x00006C9C
		protected override void Append(LoggingEvent loggingEvent)
		{
			try
			{
				byte[] bytes = this.m_encoding.GetBytes(base.RenderLoggingEvent(loggingEvent).ToCharArray());
				this.Client.Send(bytes, bytes.Length, this.RemoteEndPoint);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"Unable to send logging event to remote host ",
					this.RemoteAddress.ToString(),
					" on port ",
					this.RemotePort,
					"."
				}), e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00007D3C File Offset: 0x00006D3C
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00007D3F File Offset: 0x00006D3F
		protected override void OnClose()
		{
			base.OnClose();
			if (this.Client != null)
			{
				this.Client.Close();
				this.Client = null;
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00007D64 File Offset: 0x00006D64
		protected virtual void InitializeClientConnection()
		{
			try
			{
				if (this.LocalPort == 0)
				{
					this.Client = new UdpClient();
				}
				else
				{
					this.Client = new UdpClient(this.LocalPort);
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Could not initialize the UdpClient connection on port " + this.LocalPort.ToString(NumberFormatInfo.InvariantInfo) + ".", e, ErrorCode.GenericFailure);
				this.Client = null;
			}
		}

		// Token: 0x040000B0 RID: 176
		private IPAddress m_remoteAddress;

		// Token: 0x040000B1 RID: 177
		private int m_remotePort;

		// Token: 0x040000B2 RID: 178
		private IPEndPoint m_remoteEndPoint;

		// Token: 0x040000B3 RID: 179
		private int m_localPort;

		// Token: 0x040000B4 RID: 180
		private UdpClient m_client;

		// Token: 0x040000B5 RID: 181
		private Encoding m_encoding = Encoding.Default;
	}
}
