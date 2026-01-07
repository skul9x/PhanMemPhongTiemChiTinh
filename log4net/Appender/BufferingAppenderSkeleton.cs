using System;
using System.Collections;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000061 RID: 97
	public abstract class BufferingAppenderSkeleton : AppenderSkeleton
	{
		// Token: 0x0600026E RID: 622 RVA: 0x000073FC File Offset: 0x000063FC
		protected BufferingAppenderSkeleton() : this(true)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00007405 File Offset: 0x00006405
		protected BufferingAppenderSkeleton(bool eventMustBeFixed)
		{
			this.m_eventMustBeFixed = eventMustBeFixed;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000742A File Offset: 0x0000642A
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00007432 File Offset: 0x00006432
		public bool Lossy
		{
			get
			{
				return this.m_lossy;
			}
			set
			{
				this.m_lossy = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000743B File Offset: 0x0000643B
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00007443 File Offset: 0x00006443
		public int BufferSize
		{
			get
			{
				return this.m_bufferSize;
			}
			set
			{
				this.m_bufferSize = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000744C File Offset: 0x0000644C
		// (set) Token: 0x06000275 RID: 629 RVA: 0x00007454 File Offset: 0x00006454
		public ITriggeringEventEvaluator Evaluator
		{
			get
			{
				return this.m_evaluator;
			}
			set
			{
				this.m_evaluator = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000745D File Offset: 0x0000645D
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00007465 File Offset: 0x00006465
		public ITriggeringEventEvaluator LossyEvaluator
		{
			get
			{
				return this.m_lossyEvaluator;
			}
			set
			{
				this.m_lossyEvaluator = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000746E File Offset: 0x0000646E
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000747D File Offset: 0x0000647D
		[Obsolete("Use Fix property")]
		public virtual bool OnlyFixPartialEventData
		{
			get
			{
				return this.Fix == FixFlags.Partial;
			}
			set
			{
				if (value)
				{
					this.Fix = FixFlags.Partial;
					return;
				}
				this.Fix = FixFlags.All;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00007499 File Offset: 0x00006499
		// (set) Token: 0x0600027B RID: 635 RVA: 0x000074A1 File Offset: 0x000064A1
		public virtual FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.m_fixFlags = value;
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000074AA File Offset: 0x000064AA
		public virtual void Flush()
		{
			this.Flush(false);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000074B4 File Offset: 0x000064B4
		public virtual void Flush(bool flushLossyBuffer)
		{
			lock (this)
			{
				if (this.m_cb != null && this.m_cb.Length > 0)
				{
					if (this.m_lossy)
					{
						if (flushLossyBuffer)
						{
							if (this.m_lossyEvaluator != null)
							{
								LoggingEvent[] array = this.m_cb.PopAll();
								ArrayList arrayList = new ArrayList(array.Length);
								foreach (LoggingEvent loggingEvent in array)
								{
									if (this.m_lossyEvaluator.IsTriggeringEvent(loggingEvent))
									{
										arrayList.Add(loggingEvent);
									}
								}
								if (arrayList.Count > 0)
								{
									this.SendBuffer((LoggingEvent[])arrayList.ToArray(typeof(LoggingEvent)));
								}
							}
							else
							{
								this.m_cb.Clear();
							}
						}
					}
					else
					{
						this.SendFromBuffer(null, this.m_cb);
					}
				}
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000075A0 File Offset: 0x000065A0
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_lossy && this.m_evaluator == null)
			{
				this.ErrorHandler.Error("Appender [" + base.Name + "] is Lossy but has no Evaluator. The buffer will never be sent!");
			}
			if (this.m_bufferSize > 1)
			{
				this.m_cb = new CyclicBuffer(this.m_bufferSize);
				return;
			}
			this.m_cb = null;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00007605 File Offset: 0x00006605
		protected override void OnClose()
		{
			this.Flush(true);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00007610 File Offset: 0x00006610
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_cb == null || this.m_bufferSize <= 1)
			{
				if (!this.m_lossy || (this.m_evaluator != null && this.m_evaluator.IsTriggeringEvent(loggingEvent)) || (this.m_lossyEvaluator != null && this.m_lossyEvaluator.IsTriggeringEvent(loggingEvent)))
				{
					if (this.m_eventMustBeFixed)
					{
						loggingEvent.Fix = this.Fix;
					}
					this.SendBuffer(new LoggingEvent[]
					{
						loggingEvent
					});
					return;
				}
			}
			else
			{
				loggingEvent.Fix = this.Fix;
				LoggingEvent loggingEvent2 = this.m_cb.Append(loggingEvent);
				if (loggingEvent2 != null)
				{
					if (!this.m_lossy)
					{
						this.SendFromBuffer(loggingEvent2, this.m_cb);
						return;
					}
					if (this.m_lossyEvaluator == null || !this.m_lossyEvaluator.IsTriggeringEvent(loggingEvent2))
					{
						loggingEvent2 = null;
					}
					if (this.m_evaluator != null && this.m_evaluator.IsTriggeringEvent(loggingEvent))
					{
						this.SendFromBuffer(loggingEvent2, this.m_cb);
						return;
					}
					if (loggingEvent2 != null)
					{
						this.SendBuffer(new LoggingEvent[]
						{
							loggingEvent2
						});
						return;
					}
				}
				else if (this.m_evaluator != null && this.m_evaluator.IsTriggeringEvent(loggingEvent))
				{
					this.SendFromBuffer(null, this.m_cb);
				}
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00007738 File Offset: 0x00006738
		protected virtual void SendFromBuffer(LoggingEvent firstLoggingEvent, CyclicBuffer buffer)
		{
			LoggingEvent[] array = buffer.PopAll();
			if (firstLoggingEvent == null)
			{
				this.SendBuffer(array);
				return;
			}
			if (array.Length == 0)
			{
				this.SendBuffer(new LoggingEvent[]
				{
					firstLoggingEvent
				});
				return;
			}
			LoggingEvent[] array2 = new LoggingEvent[array.Length + 1];
			Array.Copy(array, 0, array2, 1, array.Length);
			array2[0] = firstLoggingEvent;
			this.SendBuffer(array2);
		}

		// Token: 0x06000282 RID: 642
		protected abstract void SendBuffer(LoggingEvent[] events);

		// Token: 0x040000A3 RID: 163
		private const int DEFAULT_BUFFER_SIZE = 512;

		// Token: 0x040000A4 RID: 164
		private int m_bufferSize = 512;

		// Token: 0x040000A5 RID: 165
		private CyclicBuffer m_cb;

		// Token: 0x040000A6 RID: 166
		private ITriggeringEventEvaluator m_evaluator;

		// Token: 0x040000A7 RID: 167
		private bool m_lossy;

		// Token: 0x040000A8 RID: 168
		private ITriggeringEventEvaluator m_lossyEvaluator;

		// Token: 0x040000A9 RID: 169
		private FixFlags m_fixFlags = FixFlags.All;

		// Token: 0x040000AA RID: 170
		private readonly bool m_eventMustBeFixed;
	}
}
