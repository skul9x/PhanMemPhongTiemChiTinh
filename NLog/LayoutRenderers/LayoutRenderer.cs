using System;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Render environmental information related to logging events.
	/// </summary>
	// Token: 0x02000092 RID: 146
	[NLogConfigurationItem]
	public abstract class LayoutRenderer : ISupportsInitialize, IRenderable, IDisposable
	{
		/// <summary>
		/// Gets the logging configuration this target is part of.
		/// </summary>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000A775 File Offset: 0x00008975
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000A77D File Offset: 0x0000897D
		private protected LoggingConfiguration LoggingConfiguration { protected get; private set; }

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents this instance.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x0600034D RID: 845 RVA: 0x0000A788 File Offset: 0x00008988
		public override string ToString()
		{
			LayoutRendererAttribute layoutRendererAttribute = (LayoutRendererAttribute)Attribute.GetCustomAttribute(base.GetType(), typeof(LayoutRendererAttribute));
			if (layoutRendererAttribute != null)
			{
				return "Layout Renderer: ${" + layoutRendererAttribute.Name + "}";
			}
			return base.GetType().Name;
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x0600034E RID: 846 RVA: 0x0000A7D4 File Offset: 0x000089D4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Renders the the value of layout renderer in the context of the specified log event.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>String representation of a layout renderer.</returns>
		// Token: 0x0600034F RID: 847 RVA: 0x0000A7E4 File Offset: 0x000089E4
		public string Render(LogEventInfo logEvent)
		{
			int num = this.maxRenderedLength;
			if (num > 16384)
			{
				num = 16384;
			}
			StringBuilder stringBuilder = new StringBuilder(num);
			this.Render(stringBuilder, logEvent);
			if (stringBuilder.Length > this.maxRenderedLength)
			{
				this.maxRenderedLength = stringBuilder.Length;
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000350 RID: 848 RVA: 0x0000A835 File Offset: 0x00008A35
		void ISupportsInitialize.Initialize(LoggingConfiguration configuration)
		{
			this.Initialize(configuration);
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000351 RID: 849 RVA: 0x0000A83E File Offset: 0x00008A3E
		void ISupportsInitialize.Close()
		{
			this.Close();
		}

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000352 RID: 850 RVA: 0x0000A846 File Offset: 0x00008A46
		internal void Initialize(LoggingConfiguration configuration)
		{
			if (!this.isInitialized)
			{
				this.LoggingConfiguration = configuration;
				this.isInitialized = true;
				this.InitializeLayoutRenderer();
			}
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000353 RID: 851 RVA: 0x0000A864 File Offset: 0x00008A64
		internal void Close()
		{
			if (this.isInitialized)
			{
				this.LoggingConfiguration = null;
				this.isInitialized = false;
				this.CloseLayoutRenderer();
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000A884 File Offset: 0x00008A84
		internal void Render(StringBuilder builder, LogEventInfo logEvent)
		{
			if (!this.isInitialized)
			{
				this.isInitialized = true;
				this.InitializeLayoutRenderer();
			}
			try
			{
				this.Append(builder, logEvent);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Warn("Exception in layout renderer: {0}", new object[]
				{
					ex
				});
			}
		}

		/// <summary>
		/// Renders the specified environmental information and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000355 RID: 853
		protected abstract void Append(StringBuilder builder, LogEventInfo logEvent);

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x06000356 RID: 854 RVA: 0x0000A8E4 File Offset: 0x00008AE4
		protected virtual void InitializeLayoutRenderer()
		{
		}

		/// <summary>
		/// Closes the layout renderer.
		/// </summary>      
		// Token: 0x06000357 RID: 855 RVA: 0x0000A8E6 File Offset: 0x00008AE6
		protected virtual void CloseLayoutRenderer()
		{
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing">True to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06000358 RID: 856 RVA: 0x0000A8E8 File Offset: 0x00008AE8
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}

		// Token: 0x040000FB RID: 251
		private const int MaxInitialRenderBufferLength = 16384;

		// Token: 0x040000FC RID: 252
		private int maxRenderedLength;

		// Token: 0x040000FD RID: 253
		private bool isInitialized;
	}
}
