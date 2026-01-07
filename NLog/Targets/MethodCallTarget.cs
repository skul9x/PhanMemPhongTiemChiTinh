using System;
using System.Reflection;

namespace NLog.Targets
{
	/// <summary>
	/// Calls the specified static method on each log message and passes contextual parameters to it.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/MethodCall_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/MethodCall/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/MethodCall/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000116 RID: 278
	[Target("MethodCall")]
	public sealed class MethodCallTarget : MethodCallTargetBase
	{
		/// <summary>
		/// Gets or sets the class name.
		/// </summary>
		/// <docgen category="Invocation Options" order="10" />
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00019294 File Offset: 0x00017494
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001929C File Offset: 0x0001749C
		public string ClassName { get; set; }

		/// <summary>
		/// Gets or sets the method name. The method must be public and static.
		/// </summary>
		/// <docgen category="Invocation Options" order="10" />
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x000192A5 File Offset: 0x000174A5
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x000192AD File Offset: 0x000174AD
		public string MethodName { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x000192B6 File Offset: 0x000174B6
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x000192BE File Offset: 0x000174BE
		private MethodInfo Method { get; set; }

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x06000922 RID: 2338 RVA: 0x000192C8 File Offset: 0x000174C8
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (this.ClassName != null && this.MethodName != null)
			{
				Type type = Type.GetType(this.ClassName);
				this.Method = type.GetMethod(this.MethodName);
				return;
			}
			this.Method = null;
		}

		/// <summary>
		/// Calls the specified Method.
		/// </summary>
		/// <param name="parameters">Method parameters.</param>
		// Token: 0x06000923 RID: 2339 RVA: 0x00019311 File Offset: 0x00017511
		protected override void DoInvoke(object[] parameters)
		{
			if (this.Method != null)
			{
				this.Method.Invoke(null, parameters);
			}
		}
	}
}
