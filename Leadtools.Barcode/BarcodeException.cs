using System;
using System.Runtime.Serialization;

namespace Leadtools.Barcode
{
	// Token: 0x0200024F RID: 591
	public class BarcodeException : LeadtoolsException, ISerializable
	{
		// Token: 0x06000601 RID: 1537 RVA: 0x0000C0F0 File Offset: 0x0000B4F0
		protected BarcodeException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._userMessage = false;
			this._code = BarcodeExceptionCode.InvalidType;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000BF74 File Offset: 0x0000B374
		public BarcodeException(BarcodeExceptionCode code)
		{
			this._userMessage = false;
			this._code = code;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000BF50 File Offset: 0x0000B350
		public BarcodeException(string message, BarcodeExceptionCode code) : base(message)
		{
			this._userMessage = true;
			this._code = code;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000BF28 File Offset: 0x0000B328
		public BarcodeException(string message, Exception inner) : base(message, inner)
		{
			this._userMessage = true;
			this._code = BarcodeExceptionCode.InvalidType;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000BF00 File Offset: 0x0000B300
		public BarcodeException(string message) : base(message)
		{
			this._userMessage = true;
			this._code = BarcodeExceptionCode.InvalidType;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0000BED8 File Offset: 0x0000B2D8
		public BarcodeException()
		{
			this._userMessage = false;
			this._code = BarcodeExceptionCode.InvalidType;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0000A660 File Offset: 0x00009A60
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0000A674 File Offset: 0x00009A74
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0000BF98 File Offset: 0x0000B398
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

		// Token: 0x0600060A RID: 1546 RVA: 0x0000C00C File Offset: 0x0000B40C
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

		// Token: 0x0600060B RID: 1547 RVA: 0x0000C068 File Offset: 0x0000B468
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

		// Token: 0x0600060C RID: 1548 RVA: 0x0000C118 File Offset: 0x0000B518
		internal static void CheckErrorCode(int code)
		{
			Exception exception = BarcodeException.GetException(code);
			if (exception != null)
			{
				throw exception;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0000C134 File Offset: 0x0000B534
		internal static Exception GetException(int code)
		{
			if (code < 1 && code != -417)
			{
				if (code <= -432)
				{
					if (code < -433 && code != -1481)
					{
						if (code <= -1383)
						{
							goto IL_BA;
						}
						if (code > -1380)
						{
							if (code <= -1376)
							{
								goto IL_BA;
							}
							if (code > -1370)
							{
								goto IL_BA;
							}
						}
					}
				}
				else
				{
					switch (code + 430)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 10:
					case 11:
					case 12:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
						break;
					case 7:
					case 8:
					case 9:
					case 13:
						goto IL_BA;
					default:
						goto IL_BA;
					}
				}
				return new BarcodeException((BarcodeExceptionCode)code);
				IL_BA:
				return new RasterException((RasterExceptionCode)code);
			}
			return null;
		}

		// Token: 0x040007E8 RID: 2024
		private BarcodeExceptionCode _code;

		// Token: 0x040007E9 RID: 2025
		private bool _userMessage;
	}
}
