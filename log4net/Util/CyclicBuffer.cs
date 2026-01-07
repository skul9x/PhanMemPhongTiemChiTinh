using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000C1 RID: 193
	public class CyclicBuffer
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x00011074 File Offset: 0x00010074
		public CyclicBuffer(int maxSize)
		{
			if (maxSize < 1)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("maxSize", maxSize, "Parameter: maxSize, Value: [" + maxSize + "] out of range. Non zero positive integer required");
			}
			this.m_maxSize = maxSize;
			this.m_events = new LoggingEvent[maxSize];
			this.m_first = 0;
			this.m_last = 0;
			this.m_numElems = 0;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000110DC File Offset: 0x000100DC
		public LoggingEvent Append(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent2 = this.m_events[this.m_last];
				this.m_events[this.m_last] = loggingEvent;
				if (++this.m_last == this.m_maxSize)
				{
					this.m_last = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					this.m_numElems++;
				}
				else if (++this.m_first == this.m_maxSize)
				{
					this.m_first = 0;
				}
				if (this.m_numElems < this.m_maxSize)
				{
					result = null;
				}
				else
				{
					result = loggingEvent2;
				}
			}
			return result;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000111AC File Offset: 0x000101AC
		public LoggingEvent PopOldest()
		{
			LoggingEvent result;
			lock (this)
			{
				LoggingEvent loggingEvent = null;
				if (this.m_numElems > 0)
				{
					this.m_numElems--;
					loggingEvent = this.m_events[this.m_first];
					this.m_events[this.m_first] = null;
					if (++this.m_first == this.m_maxSize)
					{
						this.m_first = 0;
					}
				}
				result = loggingEvent;
			}
			return result;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00011234 File Offset: 0x00010234
		public LoggingEvent[] PopAll()
		{
			LoggingEvent[] result;
			lock (this)
			{
				LoggingEvent[] array = new LoggingEvent[this.m_numElems];
				if (this.m_numElems > 0)
				{
					if (this.m_first < this.m_last)
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_numElems);
					}
					else
					{
						Array.Copy(this.m_events, this.m_first, array, 0, this.m_maxSize - this.m_first);
						Array.Copy(this.m_events, 0, array, this.m_maxSize - this.m_first, this.m_last);
					}
				}
				this.Clear();
				result = array;
			}
			return result;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000112EC File Offset: 0x000102EC
		public void Clear()
		{
			lock (this)
			{
				Array.Clear(this.m_events, 0, this.m_events.Length);
				this.m_first = 0;
				this.m_last = 0;
				this.m_numElems = 0;
			}
		}

		// Token: 0x17000130 RID: 304
		public LoggingEvent this[int i]
		{
			get
			{
				LoggingEvent result;
				lock (this)
				{
					if (i < 0 || i >= this.m_numElems)
					{
						result = null;
					}
					else
					{
						result = this.m_events[(this.m_first + i) % this.m_maxSize];
					}
				}
				return result;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001139C File Offset: 0x0001039C
		public int MaxSize
		{
			get
			{
				int maxSize;
				lock (this)
				{
					maxSize = this.m_maxSize;
				}
				return maxSize;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x000113D4 File Offset: 0x000103D4
		public int Length
		{
			get
			{
				int numElems;
				lock (this)
				{
					numElems = this.m_numElems;
				}
				return numElems;
			}
		}

		// Token: 0x040001F3 RID: 499
		private LoggingEvent[] m_events;

		// Token: 0x040001F4 RID: 500
		private int m_first;

		// Token: 0x040001F5 RID: 501
		private int m_last;

		// Token: 0x040001F6 RID: 502
		private int m_numElems;

		// Token: 0x040001F7 RID: 503
		private int m_maxSize;
	}
}
