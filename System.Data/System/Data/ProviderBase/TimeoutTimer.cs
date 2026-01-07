using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CF RID: 719
	internal class TimeoutTimer
	{
		// Token: 0x06002B50 RID: 11088 RVA: 0x0011D504 File Offset: 0x0011C904
		internal static TimeoutTimer StartSecondsTimeout(int seconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer.SetTimeoutSeconds(seconds);
			return timeoutTimer;
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0011D520 File Offset: 0x0011C920
		internal static TimeoutTimer StartMillisecondsTimeout(long milliseconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer._originalTimerTicks = milliseconds * 10000L;
			timeoutTimer._timerExpire = checked(ADP.TimerCurrent() + timeoutTimer._originalTimerTicks);
			timeoutTimer._isInfiniteTimeout = false;
			return timeoutTimer;
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0011D55C File Offset: 0x0011C95C
		internal void SetTimeoutSeconds(int seconds)
		{
			if (TimeoutTimer.InfiniteTimeout == (long)seconds)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._originalTimerTicks = ADP.TimerFromSeconds(seconds);
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0011D5A0 File Offset: 0x0011C9A0
		internal void Reset()
		{
			if (TimeoutTimer.InfiniteTimeout == this._originalTimerTicks)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x0011D5DC File Offset: 0x0011C9DC
		internal bool IsExpired
		{
			get
			{
				return !this.IsInfinite && ADP.TimerHasExpired(this._timerExpire);
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x0011D600 File Offset: 0x0011CA00
		internal bool IsInfinite
		{
			get
			{
				return this._isInfiniteTimeout;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x0011D614 File Offset: 0x0011CA14
		internal long LegacyTimerExpire
		{
			get
			{
				if (!this._isInfiniteTimeout)
				{
					return this._timerExpire;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x0011D63C File Offset: 0x0011CA3C
		internal long MillisecondsRemaining
		{
			get
			{
				long num;
				if (this._isInfiniteTimeout)
				{
					num = long.MaxValue;
				}
				else
				{
					num = ADP.TimerRemainingMilliseconds(this._timerExpire);
					if (0L > num)
					{
						num = 0L;
					}
				}
				return num;
			}
		}

		// Token: 0x04001BBE RID: 7102
		private long _timerExpire;

		// Token: 0x04001BBF RID: 7103
		private bool _isInfiniteTimeout;

		// Token: 0x04001BC0 RID: 7104
		private long _originalTimerTicks;

		// Token: 0x04001BC1 RID: 7105
		internal static readonly long InfiniteTimeout;
	}
}
