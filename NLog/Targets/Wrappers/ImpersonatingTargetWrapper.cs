using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using NLog.Common;
using NLog.Internal;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Impersonates another user for the duration of the write.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/ImpersonatingWrapper_target">Documentation on NLog Wiki</seealso>
	// Token: 0x02000131 RID: 305
	[Target("ImpersonatingWrapper", IsWrapper = true)]
	public class ImpersonatingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.ImpersonatingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x060009F8 RID: 2552 RVA: 0x0001B3E0 File Offset: 0x000195E0
		public ImpersonatingTargetWrapper() : this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.ImpersonatingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		// Token: 0x060009F9 RID: 2553 RVA: 0x0001B3E9 File Offset: 0x000195E9
		public ImpersonatingTargetWrapper(Target wrappedTarget)
		{
			this.Domain = ".";
			this.LogOnType = SecurityLogOnType.Interactive;
			this.LogOnProvider = LogOnProviderType.Default;
			this.ImpersonationLevel = SecurityImpersonationLevel.Impersonation;
			base.WrappedTarget = wrappedTarget;
		}

		/// <summary>
		/// Gets or sets username to change context to.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0001B423 File Offset: 0x00019623
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x0001B42B File Offset: 0x0001962B
		public string UserName { get; set; }

		/// <summary>
		/// Gets or sets the user account password.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0001B434 File Offset: 0x00019634
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x0001B43C File Offset: 0x0001963C
		public string Password { get; set; }

		/// <summary>
		/// Gets or sets Windows domain name to change context to.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0001B445 File Offset: 0x00019645
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x0001B44D File Offset: 0x0001964D
		[DefaultValue(".")]
		public string Domain { get; set; }

		/// <summary>
		/// Gets or sets the Logon Type.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0001B456 File Offset: 0x00019656
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x0001B45E File Offset: 0x0001965E
		public SecurityLogOnType LogOnType { get; set; }

		/// <summary>
		/// Gets or sets the type of the logon provider.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0001B467 File Offset: 0x00019667
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x0001B46F File Offset: 0x0001966F
		public LogOnProviderType LogOnProvider { get; set; }

		/// <summary>
		/// Gets or sets the required impersonation level.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0001B478 File Offset: 0x00019678
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0001B480 File Offset: 0x00019680
		public SecurityImpersonationLevel ImpersonationLevel { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to revert to the credentials of the process instead of impersonating another user.
		/// </summary>
		/// <docgen category="Impersonation Options" order="10" />
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0001B489 File Offset: 0x00019689
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x0001B491 File Offset: 0x00019691
		[DefaultValue(false)]
		public bool RevertToSelf { get; set; }

		/// <summary>
		/// Initializes the impersonation context.
		/// </summary>
		// Token: 0x06000A08 RID: 2568 RVA: 0x0001B49C File Offset: 0x0001969C
		protected override void InitializeTarget()
		{
			if (!this.RevertToSelf)
			{
				this.newIdentity = this.CreateWindowsIdentity(out this.duplicateTokenHandle);
			}
			using (this.DoImpersonate())
			{
				base.InitializeTarget();
			}
		}

		/// <summary>
		/// Closes the impersonation context.
		/// </summary>
		// Token: 0x06000A09 RID: 2569 RVA: 0x0001B4EC File Offset: 0x000196EC
		protected override void CloseTarget()
		{
			using (this.DoImpersonate())
			{
				base.CloseTarget();
			}
			if (this.duplicateTokenHandle != IntPtr.Zero)
			{
				NativeMethods.CloseHandle(this.duplicateTokenHandle);
				this.duplicateTokenHandle = IntPtr.Zero;
			}
			if (this.newIdentity != null)
			{
				this.newIdentity.Dispose();
				this.newIdentity = null;
			}
		}

		/// <summary>
		/// Changes the security context, forwards the call to the <see cref="P:NLog.Targets.Wrappers.WrapperTargetBase.WrappedTarget" />.Write()
		/// and switches the context back to original.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000A0A RID: 2570 RVA: 0x0001B568 File Offset: 0x00019768
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			using (this.DoImpersonate())
			{
				base.WrappedTarget.WriteAsyncLogEvent(logEvent);
			}
		}

		/// <summary>
		/// Changes the security context, forwards the call to the <see cref="P:NLog.Targets.Wrappers.WrapperTargetBase.WrappedTarget" />.Write()
		/// and switches the context back to original.
		/// </summary>
		/// <param name="logEvents">Log events.</param>
		// Token: 0x06000A0B RID: 2571 RVA: 0x0001B5A4 File Offset: 0x000197A4
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			using (this.DoImpersonate())
			{
				base.WrappedTarget.WriteAsyncLogEvents(logEvents);
			}
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000A0C RID: 2572 RVA: 0x0001B5E0 File Offset: 0x000197E0
		protected override void FlushAsync(AsyncContinuation asyncContinuation)
		{
			using (this.DoImpersonate())
			{
				base.WrappedTarget.Flush(asyncContinuation);
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0001B61C File Offset: 0x0001981C
		private IDisposable DoImpersonate()
		{
			if (this.RevertToSelf)
			{
				return new ImpersonatingTargetWrapper.ContextReverter(WindowsIdentity.Impersonate(IntPtr.Zero));
			}
			return new ImpersonatingTargetWrapper.ContextReverter(this.newIdentity.Impersonate());
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0001B648 File Offset: 0x00019848
		private WindowsIdentity CreateWindowsIdentity(out IntPtr handle)
		{
			IntPtr intPtr;
			if (!NativeMethods.LogonUser(this.UserName, this.Domain, this.Password, (int)this.LogOnType, (int)this.LogOnProvider, out intPtr))
			{
				throw Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error());
			}
			if (!NativeMethods.DuplicateToken(intPtr, (int)this.ImpersonationLevel, out handle))
			{
				NativeMethods.CloseHandle(intPtr);
				throw Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error());
			}
			NativeMethods.CloseHandle(intPtr);
			return new WindowsIdentity(handle);
		}

		// Token: 0x04000342 RID: 834
		private WindowsIdentity newIdentity;

		// Token: 0x04000343 RID: 835
		private IntPtr duplicateTokenHandle = IntPtr.Zero;

		/// <summary>
		/// Helper class which reverts the given <see cref="T:System.Security.Principal.WindowsImpersonationContext" /> 
		/// to its original value as part of <see cref="M:System.IDisposable.Dispose" />.
		/// </summary>
		// Token: 0x02000132 RID: 306
		internal class ContextReverter : IDisposable
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.ImpersonatingTargetWrapper.ContextReverter" /> class.
			/// </summary>
			/// <param name="windowsImpersonationContext">The windows impersonation context.</param>
			// Token: 0x06000A0F RID: 2575 RVA: 0x0001B6BA File Offset: 0x000198BA
			public ContextReverter(WindowsImpersonationContext windowsImpersonationContext)
			{
				this.wic = windowsImpersonationContext;
			}

			/// <summary>
			/// Reverts the impersonation context.
			/// </summary>
			// Token: 0x06000A10 RID: 2576 RVA: 0x0001B6C9 File Offset: 0x000198C9
			public void Dispose()
			{
				this.wic.Undo();
			}

			// Token: 0x0400034B RID: 843
			private WindowsImpersonationContext wic;
		}
	}
}
