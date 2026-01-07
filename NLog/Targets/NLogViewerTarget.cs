using System;
using System.Collections.Generic;
using NLog.Config;
using NLog.LayoutRenderers;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages to the remote instance of NLog Viewer. 
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/NLogViewer_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/NLogViewer/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/NLogViewer/Simple/Example.cs" />
	/// <p>
	/// NOTE: If your receiver application is ever likely to be off-line, don't use TCP protocol
	/// or you'll get TCP timeouts and your application will crawl. 
	/// Either switch to UDP transport or use <a href="target.AsyncWrapper.html">AsyncWrapper</a> target
	/// so that your application threads will not be blocked by the timing-out connection attempts.
	/// </p>
	/// </example>
	// Token: 0x020000FC RID: 252
	[Target("NLogViewer")]
	public class NLogViewerTarget : NetworkTarget
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NLogViewerTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x060007BA RID: 1978 RVA: 0x000157A5 File Offset: 0x000139A5
		public NLogViewerTarget()
		{
			this.Parameters = new List<NLogViewerParameterInfo>();
			this.Renderer.Parameters = this.Parameters;
			base.NewLine = false;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include NLog-specific extensions to log4j schema.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x000157DB File Offset: 0x000139DB
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x000157E8 File Offset: 0x000139E8
		public bool IncludeNLogData
		{
			get
			{
				return this.Renderer.IncludeNLogData;
			}
			set
			{
				this.Renderer.IncludeNLogData = value;
			}
		}

		/// <summary>
		/// Gets or sets the AppInfo field. By default it's the friendly name of the current AppDomain.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x000157F6 File Offset: 0x000139F6
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00015803 File Offset: 0x00013A03
		public string AppInfo
		{
			get
			{
				return this.Renderer.AppInfo;
			}
			set
			{
				this.Renderer.AppInfo = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include call site (class and method name) in the information sent over the network.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00015811 File Offset: 0x00013A11
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0001581E File Offset: 0x00013A1E
		public bool IncludeCallSite
		{
			get
			{
				return this.Renderer.IncludeCallSite;
			}
			set
			{
				this.Renderer.IncludeCallSite = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include source info (file name and line number) in the information sent over the network.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0001582C File Offset: 0x00013A2C
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00015839 File Offset: 0x00013A39
		public bool IncludeSourceInfo
		{
			get
			{
				return this.Renderer.IncludeSourceInfo;
			}
			set
			{
				this.Renderer.IncludeSourceInfo = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include <see cref="T:NLog.MappedDiagnosticsContext" /> dictionary contents.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00015847 File Offset: 0x00013A47
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00015854 File Offset: 0x00013A54
		public bool IncludeMdc
		{
			get
			{
				return this.Renderer.IncludeMdc;
			}
			set
			{
				this.Renderer.IncludeMdc = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include <see cref="T:NLog.NestedDiagnosticsContext" /> stack contents.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00015862 File Offset: 0x00013A62
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0001586F File Offset: 0x00013A6F
		public bool IncludeNdc
		{
			get
			{
				return this.Renderer.IncludeNdc;
			}
			set
			{
				this.Renderer.IncludeNdc = value;
			}
		}

		/// <summary>
		/// Gets or sets the NDC item separator.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001587D File Offset: 0x00013A7D
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0001588A File Offset: 0x00013A8A
		public string NdcItemSeparator
		{
			get
			{
				return this.Renderer.NdcItemSeparator;
			}
			set
			{
				this.Renderer.NdcItemSeparator = value;
			}
		}

		/// <summary>
		/// Gets the collection of parameters. Each parameter contains a mapping
		/// between NLog layout and a named parameter.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00015898 File Offset: 0x00013A98
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x000158A0 File Offset: 0x00013AA0
		[ArrayParameter(typeof(NLogViewerParameterInfo), "parameter")]
		public IList<NLogViewerParameterInfo> Parameters { get; private set; }

		/// <summary>
		/// Gets the layout renderer which produces Log4j-compatible XML events.
		/// </summary>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x000158A9 File Offset: 0x00013AA9
		public Log4JXmlEventLayoutRenderer Renderer
		{
			get
			{
				return this.layout.Renderer;
			}
		}

		/// <summary>
		/// Gets or sets the instance of <see cref="T:NLog.Layouts.Log4JXmlEventLayout" /> that is used to format log messages.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x000158B6 File Offset: 0x00013AB6
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x000158BE File Offset: 0x00013ABE
		public override Layout Layout
		{
			get
			{
				return this.layout;
			}
			set
			{
			}
		}

		// Token: 0x0400023D RID: 573
		private readonly Log4JXmlEventLayout layout = new Log4JXmlEventLayout();
	}
}
