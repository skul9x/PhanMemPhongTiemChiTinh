using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Filter;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200001F RID: 31
	public abstract class AppenderSkeleton : IBulkAppender, IAppender, IOptionHandler
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00003548 File Offset: 0x00002548
		protected AppenderSkeleton()
		{
			this.m_errorHandler = new OnlyOnceErrorHandler(base.GetType().Name);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003568 File Offset: 0x00002568
		~AppenderSkeleton()
		{
			if (!this.m_closed)
			{
				LogLog.Debug("AppenderSkeleton: Finalizing appender named [" + this.m_name + "].");
				this.Close();
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000035B8 File Offset: 0x000025B8
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000035C0 File Offset: 0x000025C0
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000035C9 File Offset: 0x000025C9
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000035D4 File Offset: 0x000025D4
		public virtual IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn("AppenderSkeleton: You have tried to set a null error-handler.");
					}
					else
					{
						this.m_errorHandler = value;
					}
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003618 File Offset: 0x00002618
		public virtual IFilter FilterHead
		{
			get
			{
				return this.m_headFilter;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003620 File Offset: 0x00002620
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003628 File Offset: 0x00002628
		public virtual ILayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003631 File Offset: 0x00002631
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003633 File Offset: 0x00002633
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x0000363B File Offset: 0x0000263B
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003644 File Offset: 0x00002644
		public void Close()
		{
			lock (this)
			{
				if (!this.m_closed)
				{
					this.OnClose();
					this.m_closed = true;
				}
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003688 File Offset: 0x00002688
		public void DoAppend(LoggingEvent loggingEvent)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						if (this.FilterEvent(loggingEvent) && this.PreAppendCheck())
						{
							this.Append(loggingEvent);
						}
					}
					catch (Exception e)
					{
						this.ErrorHandler.Error("Failed in DoAppend", e);
					}
					catch
					{
						this.ErrorHandler.Error("Failed in DoAppend (unknown exception)");
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003760 File Offset: 0x00002760
		public void DoAppend(LoggingEvent[] loggingEvents)
		{
			lock (this)
			{
				if (this.m_closed)
				{
					this.ErrorHandler.Error("Attempted to append to closed appender named [" + this.m_name + "].");
				}
				else if (!this.m_recursiveGuard)
				{
					try
					{
						this.m_recursiveGuard = true;
						ArrayList arrayList = new ArrayList(loggingEvents.Length);
						foreach (LoggingEvent loggingEvent in loggingEvents)
						{
							if (this.FilterEvent(loggingEvent))
							{
								arrayList.Add(loggingEvent);
							}
						}
						if (arrayList.Count > 0 && this.PreAppendCheck())
						{
							this.Append((LoggingEvent[])arrayList.ToArray(typeof(LoggingEvent)));
						}
					}
					catch (Exception e)
					{
						this.ErrorHandler.Error("Failed in Bulk DoAppend", e);
					}
					catch
					{
						this.ErrorHandler.Error("Failed in Bulk DoAppend (unknown exception)");
					}
					finally
					{
						this.m_recursiveGuard = false;
					}
				}
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003888 File Offset: 0x00002888
		protected virtual bool FilterEvent(LoggingEvent loggingEvent)
		{
			if (!this.IsAsSevereAsThreshold(loggingEvent.Level))
			{
				return false;
			}
			IFilter filter = this.FilterHead;
			while (filter != null)
			{
				switch (filter.Decide(loggingEvent))
				{
				case FilterDecision.Deny:
					return false;
				case FilterDecision.Neutral:
					filter = filter.Next;
					break;
				case FilterDecision.Accept:
					filter = null;
					break;
				}
			}
			return true;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000038E0 File Offset: 0x000028E0
		public virtual void AddFilter(IFilter filter)
		{
			if (filter == null)
			{
				throw new ArgumentNullException("filter param must not be null");
			}
			if (this.m_headFilter == null)
			{
				this.m_tailFilter = filter;
				this.m_headFilter = filter;
				return;
			}
			this.m_tailFilter.Next = filter;
			this.m_tailFilter = filter;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003928 File Offset: 0x00002928
		public virtual void ClearFilters()
		{
			this.m_headFilter = (this.m_tailFilter = null);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003945 File Offset: 0x00002945
		protected virtual bool IsAsSevereAsThreshold(Level level)
		{
			return this.m_threshold == null || level >= this.m_threshold;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00003963 File Offset: 0x00002963
		protected virtual void OnClose()
		{
		}

		// Token: 0x060000CE RID: 206
		protected abstract void Append(LoggingEvent loggingEvent);

		// Token: 0x060000CF RID: 207 RVA: 0x00003968 File Offset: 0x00002968
		protected virtual void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				this.Append(loggingEvent);
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003990 File Offset: 0x00002990
		protected virtual bool PreAppendCheck()
		{
			if (this.m_layout == null && this.RequiresLayout)
			{
				this.ErrorHandler.Error("AppenderSkeleton: No layout set for the appender named [" + this.m_name + "].");
				return false;
			}
			return true;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000039C8 File Offset: 0x000029C8
		protected string RenderLoggingEvent(LoggingEvent loggingEvent)
		{
			if (this.m_renderWriter == null)
			{
				this.m_renderWriter = new ReusableStringWriter(CultureInfo.InvariantCulture);
			}
			this.m_renderWriter.Reset(1024, 256);
			this.RenderLoggingEvent(this.m_renderWriter, loggingEvent);
			return this.m_renderWriter.ToString();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003A1C File Offset: 0x00002A1C
		protected void RenderLoggingEvent(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (this.m_layout == null)
			{
				throw new InvalidOperationException("A layout must be set");
			}
			if (!this.m_layout.IgnoresException)
			{
				this.m_layout.Format(writer, loggingEvent);
				return;
			}
			string exceptionString = loggingEvent.GetExceptionString();
			if (exceptionString != null && exceptionString.Length > 0)
			{
				this.m_layout.Format(writer, loggingEvent);
				writer.WriteLine(exceptionString);
				return;
			}
			this.m_layout.Format(writer, loggingEvent);
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003A8C File Offset: 0x00002A8C
		protected virtual bool RequiresLayout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000025 RID: 37
		private const int c_renderBufferSize = 256;

		// Token: 0x04000026 RID: 38
		private const int c_renderBufferMaxCapacity = 1024;

		// Token: 0x04000027 RID: 39
		private ILayout m_layout;

		// Token: 0x04000028 RID: 40
		private string m_name;

		// Token: 0x04000029 RID: 41
		private Level m_threshold;

		// Token: 0x0400002A RID: 42
		private IErrorHandler m_errorHandler;

		// Token: 0x0400002B RID: 43
		private IFilter m_headFilter;

		// Token: 0x0400002C RID: 44
		private IFilter m_tailFilter;

		// Token: 0x0400002D RID: 45
		private bool m_closed;

		// Token: 0x0400002E RID: 46
		private bool m_recursiveGuard;

		// Token: 0x0400002F RID: 47
		private ReusableStringWriter m_renderWriter;
	}
}
