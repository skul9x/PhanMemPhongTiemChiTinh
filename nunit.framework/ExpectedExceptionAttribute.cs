using System;

namespace NUnit.Framework
{
	// Token: 0x02000031 RID: 49
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public sealed class ExpectedExceptionAttribute : Attribute
	{
		// Token: 0x06000125 RID: 293 RVA: 0x000043E8 File Offset: 0x000033E8
		public ExpectedExceptionAttribute(Type exceptionType)
		{
			this.expectedException = exceptionType;
			this.expectedExceptionName = exceptionType.FullName;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00004406 File Offset: 0x00003406
		public ExpectedExceptionAttribute(string exceptionName)
		{
			this.expectedExceptionName = exceptionName;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00004418 File Offset: 0x00003418
		public ExpectedExceptionAttribute(Type exceptionType, string expectedMessage)
		{
			this.expectedException = exceptionType;
			this.expectedMessage = expectedMessage;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00004431 File Offset: 0x00003431
		public ExpectedExceptionAttribute(string exceptionName, string expectedMessage)
		{
			this.expectedExceptionName = exceptionName;
			this.expectedMessage = expectedMessage;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000444C File Offset: 0x0000344C
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00004464 File Offset: 0x00003464
		public Type ExceptionType
		{
			get
			{
				return this.expectedException;
			}
			set
			{
				this.expectedException = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00004470 File Offset: 0x00003470
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00004488 File Offset: 0x00003488
		public string ExceptionName
		{
			get
			{
				return this.expectedExceptionName;
			}
			set
			{
				this.expectedExceptionName = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00004494 File Offset: 0x00003494
		// (set) Token: 0x0600012E RID: 302 RVA: 0x000044AC File Offset: 0x000034AC
		public string ExpectedMessage
		{
			get
			{
				return this.expectedMessage;
			}
			set
			{
				this.expectedMessage = value;
			}
		}

		// Token: 0x04000020 RID: 32
		private Type expectedException;

		// Token: 0x04000021 RID: 33
		private string expectedExceptionName;

		// Token: 0x04000022 RID: 34
		private string expectedMessage;
	}
}
