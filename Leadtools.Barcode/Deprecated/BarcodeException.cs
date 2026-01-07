using System;
using System.Runtime.Serialization;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001FA RID: 506
	public class BarcodeException : LeadtoolsException, ISerializable
	{
		// Token: 0x06000338 RID: 824 RVA: 0x000067E4 File Offset: 0x00005BE4
		protected BarcodeException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._userMessage = false;
			this._code = BarcodeExceptionCode.NoData;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00006668 File Offset: 0x00005A68
		public BarcodeException(BarcodeExceptionCode code)
		{
			this._userMessage = false;
			this._code = code;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00006644 File Offset: 0x00005A44
		public BarcodeException(string message, BarcodeExceptionCode code) : base(message)
		{
			this._userMessage = true;
			this._code = code;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000661C File Offset: 0x00005A1C
		public BarcodeException(string message, Exception inner) : base(message, inner)
		{
			this._userMessage = true;
			this._code = BarcodeExceptionCode.NoData;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000065F4 File Offset: 0x000059F4
		public BarcodeException(string message) : base(message)
		{
			this._userMessage = true;
			this._code = BarcodeExceptionCode.NoData;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000065CC File Offset: 0x000059CC
		public BarcodeException()
		{
			this._userMessage = false;
			this._code = BarcodeExceptionCode.NoData;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00005450 File Offset: 0x00004850
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00005464 File Offset: 0x00004864
		public BarcodeExceptionCode Code
		{
			get
			{
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000668C File Offset: 0x00005A8C
		public override string Message
		{
			get
			{
				if (this._userMessage)
				{
					return base.Message;
				}
				int num = 0;
				if (0 < BarcodeExceptionMessages.Messages.Length)
				{
					while (BarcodeExceptionMessages.Messages[num].Code != this.Code)
					{
						num++;
						if (num >= BarcodeExceptionMessages.Messages.Length)
						{
							goto IL_52;
						}
					}
					return BarcodeExceptionMessages.Messages[num].Message;
				}
				IL_52:
				return string.Format("Leadtools error: {0}", this.Code);
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00006700 File Offset: 0x00005B00
		public static string GetCodeMessage(BarcodeExceptionCode code)
		{
			int num = 0;
			if (0 < BarcodeExceptionMessages.Messages.Length)
			{
				while (BarcodeExceptionMessages.Messages[num].Code != code)
				{
					num++;
					if (num >= BarcodeExceptionMessages.Messages.Length)
					{
						goto IL_3E;
					}
				}
				return BarcodeExceptionMessages.Messages[num].Message;
			}
			IL_3E:
			throw new ArgumentException("Invalid code", "code");
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000675C File Offset: 0x00005B5C
		public static void SetCodeMessage(BarcodeExceptionCode code, string message)
		{
			lock (BarcodeExceptionMessages.Messages)
			{
				for (int i = 0; i < BarcodeExceptionMessages.Messages.Length; i++)
				{
					if (BarcodeExceptionMessages.Messages[i].Code == code)
					{
						BarcodeExceptionMessages.Messages[i].Message = message;
						return;
					}
				}
			}
			throw new ArgumentException("Invalid code", "code");
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000680C File Offset: 0x00005C0C
		internal static void CheckErrorCode(int code)
		{
			if (code >= 1)
			{
				return;
			}
			if (code >= -1382 && (code <= -1380 || (code > -434 && code <= -410)))
			{
				throw new BarcodeException((BarcodeExceptionCode)code);
			}
			throw new RasterException((RasterExceptionCode)code);
		}

		// Token: 0x040005DA RID: 1498
		private BarcodeExceptionCode _code;

		// Token: 0x040005DB RID: 1499
		private bool _userMessage;
	}
}
