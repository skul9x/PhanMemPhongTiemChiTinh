using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069E RID: 1694
	[__DynamicallyInvokable]
	[Serializable]
	public class RegexMatchTimeoutException : TimeoutException, ISerializable
	{
		// Token: 0x06003F0E RID: 16142 RVA: 0x00106FDD File Offset: 0x001051DD
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout) : base(SR.GetString("RegexMatchTimeoutException_Occurred"))
		{
			this.Init(regexInput, regexPattern, matchTimeout);
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x00107005 File Offset: 0x00105205
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException()
		{
			this.Init();
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x00107020 File Offset: 0x00105220
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message) : base(message)
		{
			this.Init();
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x0010703C File Offset: 0x0010523C
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message, Exception inner) : base(message, inner)
		{
			this.Init();
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x0010705C File Offset: 0x0010525C
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			string @string = info.GetString("regexInput");
			string string2 = info.GetString("regexPattern");
			TimeSpan timeout = TimeSpan.FromTicks(info.GetInt64("timeoutTicks"));
			this.Init(@string, string2, timeout);
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x001070B0 File Offset: 0x001052B0
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("regexInput", this.regexInput);
			si.AddValue("regexPattern", this.regexPattern);
			si.AddValue("timeoutTicks", this.matchTimeout.Ticks);
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x001070FD File Offset: 0x001052FD
		private void Init()
		{
			this.Init("", "", TimeSpan.FromTicks(-1L));
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00107116 File Offset: 0x00105316
		private void Init(string input, string pattern, TimeSpan timeout)
		{
			this.regexInput = input;
			this.regexPattern = pattern;
			this.matchTimeout = timeout;
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x0010712D File Offset: 0x0010532D
		[__DynamicallyInvokable]
		public string Pattern
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexPattern;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x00107135 File Offset: 0x00105335
		[__DynamicallyInvokable]
		public string Input
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexInput;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x0010713D File Offset: 0x0010533D
		[__DynamicallyInvokable]
		public TimeSpan MatchTimeout
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.matchTimeout;
			}
		}

		// Token: 0x04002DEA RID: 11754
		private string regexInput;

		// Token: 0x04002DEB RID: 11755
		private string regexPattern;

		// Token: 0x04002DEC RID: 11756
		private TimeSpan matchTimeout = TimeSpan.FromTicks(-1L);
	}
}
