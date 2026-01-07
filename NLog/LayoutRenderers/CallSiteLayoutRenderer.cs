using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The call site (class name, method name and source information).
	/// </summary>
	// Token: 0x02000097 RID: 151
	[ThreadAgnostic]
	[LayoutRenderer("callsite")]
	public class CallSiteLayoutRenderer : LayoutRenderer, IUsesStackTrace
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.CallSiteLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000375 RID: 885 RVA: 0x0000AC08 File Offset: 0x00008E08
		public CallSiteLayoutRenderer()
		{
			this.ClassName = true;
			this.MethodName = true;
			this.FileName = false;
			this.IncludeSourcePath = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to render the class name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000AC2C File Offset: 0x00008E2C
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000AC34 File Offset: 0x00008E34
		[DefaultValue(true)]
		public bool ClassName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to render the method name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000AC3D File Offset: 0x00008E3D
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000AC45 File Offset: 0x00008E45
		[DefaultValue(true)]
		public bool MethodName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to render the source file name and line number.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000AC4E File Offset: 0x00008E4E
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000AC56 File Offset: 0x00008E56
		[DefaultValue(false)]
		public bool FileName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include source file path.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000AC5F File Offset: 0x00008E5F
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000AC67 File Offset: 0x00008E67
		[DefaultValue(true)]
		public bool IncludeSourcePath { get; set; }

		/// <summary>
		/// Gets the level of stack trace information required by the implementing class.
		/// </summary>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0000AC70 File Offset: 0x00008E70
		StackTraceUsage IUsesStackTrace.StackTraceUsage
		{
			get
			{
				if (this.FileName)
				{
					return StackTraceUsage.WithSource;
				}
				return StackTraceUsage.WithoutSource;
			}
		}

		/// <summary>
		/// Renders the call site and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600037F RID: 895 RVA: 0x0000AC80 File Offset: 0x00008E80
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			StackFrame userStackFrame = logEvent.UserStackFrame;
			if (userStackFrame != null)
			{
				MethodBase method = userStackFrame.GetMethod();
				if (this.ClassName)
				{
					if (method.DeclaringType != null)
					{
						builder.Append(method.DeclaringType.FullName);
					}
					else
					{
						builder.Append("<no type>");
					}
				}
				if (this.MethodName)
				{
					if (this.ClassName)
					{
						builder.Append(".");
					}
					if (method != null)
					{
						builder.Append(method.Name);
					}
					else
					{
						builder.Append("<no method>");
					}
				}
				if (this.FileName)
				{
					string fileName = userStackFrame.GetFileName();
					if (fileName != null)
					{
						builder.Append("(");
						if (this.IncludeSourcePath)
						{
							builder.Append(fileName);
						}
						else
						{
							builder.Append(Path.GetFileName(fileName));
						}
						builder.Append(":");
						builder.Append(userStackFrame.GetFileLineNumber());
						builder.Append(")");
					}
				}
			}
		}
	}
}
