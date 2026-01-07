using System;
using System.Threading;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x02000016 RID: 22
	internal abstract class AsyncResult : IAsyncResult
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00004D77 File Offset: 0x00002F77
		protected AsyncResult(AsyncCallback callback, object state)
		{
			this._completionCallback = callback;
			this._state = state;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004D98 File Offset: 0x00002F98
		public object AsyncState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004DA0 File Offset: 0x00002FA0
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				lock (this._manualResetEventLock)
				{
					if (this._manualResetEvent == null)
					{
						this._manualResetEvent = new ManualResetEvent(this._isCompleted);
					}
				}
				return this._manualResetEvent;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004DFC File Offset: 0x00002FFC
		public bool CompletedSynchronously
		{
			get
			{
				return this._completedSynchronously;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00004E04 File Offset: 0x00003004
		public bool HasCallback
		{
			get
			{
				return this._completionCallback != null;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004E12 File Offset: 0x00003012
		public bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004E1A File Offset: 0x0000301A
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00004E22 File Offset: 0x00003022
		protected Action<AsyncResult, Exception> OnCompleting { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004E2B File Offset: 0x0000302B
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004E33 File Offset: 0x00003033
		protected Action<AsyncCallback, IAsyncResult> VirtualCallback { get; set; }

		// Token: 0x060000DD RID: 221 RVA: 0x00004E3C File Offset: 0x0000303C
		protected void Complete(bool didCompleteSynchronously)
		{
			if (this._isCompleted)
			{
				throw Error.InvalidOperation(SRResources.AsyncResultCompletedTwice, new object[]
				{
					base.GetType()
				});
			}
			this._completedSynchronously = didCompleteSynchronously;
			if (this.OnCompleting != null)
			{
				try
				{
					this.OnCompleting(this, this._exception);
				}
				catch (Exception exception)
				{
					this._exception = exception;
				}
			}
			if (didCompleteSynchronously)
			{
				this._isCompleted = true;
			}
			else
			{
				lock (this._manualResetEventLock)
				{
					this._isCompleted = true;
					if (this._manualResetEvent != null)
					{
						this._manualResetEvent.Set();
					}
				}
			}
			if (this._completionCallback != null)
			{
				try
				{
					if (this.VirtualCallback != null)
					{
						this.VirtualCallback(this._completionCallback, this);
					}
					else
					{
						this._completionCallback(this);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004F3C File Offset: 0x0000313C
		protected void Complete(bool didCompleteSynchronously, Exception error)
		{
			this._exception = error;
			this.Complete(didCompleteSynchronously);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004F4C File Offset: 0x0000314C
		private static void AsyncCompletionWrapperCallback(IAsyncResult result)
		{
			if (result == null)
			{
				throw Error.InvalidOperation(SRResources.InvalidNullAsyncResult, new object[0]);
			}
			if (result.CompletedSynchronously)
			{
				return;
			}
			AsyncResult asyncResult = (AsyncResult)result.AsyncState;
			if (!asyncResult.OnContinueAsyncCompletion(result))
			{
				return;
			}
			AsyncResult.AsyncCompletion nextCompletion = asyncResult.GetNextCompletion();
			if (nextCompletion == null)
			{
				AsyncResult.ThrowInvalidAsyncResult(result);
			}
			bool flag = false;
			Exception error = null;
			try
			{
				flag = nextCompletion(result);
			}
			catch (Exception ex)
			{
				flag = true;
				error = ex;
			}
			if (flag)
			{
				asyncResult.Complete(false, error);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004FD0 File Offset: 0x000031D0
		protected virtual bool OnContinueAsyncCompletion(IAsyncResult result)
		{
			return true;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004FD3 File Offset: 0x000031D3
		protected void SetBeforePrepareAsyncCompletionAction(Action completionAction)
		{
			this._beforePrepareAsyncCompletionAction = completionAction;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004FDC File Offset: 0x000031DC
		protected void SetCheckSyncValidationFunc(Func<IAsyncResult, bool> validationFunc)
		{
			this._checkSyncValidationFunc = validationFunc;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004FE5 File Offset: 0x000031E5
		protected AsyncCallback PrepareAsyncCompletion(AsyncResult.AsyncCompletion callback)
		{
			if (this._beforePrepareAsyncCompletionAction != null)
			{
				this._beforePrepareAsyncCompletionAction();
			}
			this._nextAsyncCompletion = callback;
			if (AsyncResult._asyncCompletionWrapperCallback == null)
			{
				AsyncResult._asyncCompletionWrapperCallback = new AsyncCallback(AsyncResult.AsyncCompletionWrapperCallback);
			}
			return AsyncResult._asyncCompletionWrapperCallback;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005020 File Offset: 0x00003220
		protected bool CheckSyncContinue(IAsyncResult result)
		{
			AsyncResult.AsyncCompletion asyncCompletion;
			return this.TryContinueHelper(result, out asyncCompletion);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005038 File Offset: 0x00003238
		protected bool SyncContinue(IAsyncResult result)
		{
			AsyncResult.AsyncCompletion asyncCompletion;
			return this.TryContinueHelper(result, out asyncCompletion) && asyncCompletion(result);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000505C File Offset: 0x0000325C
		private bool TryContinueHelper(IAsyncResult result, out AsyncResult.AsyncCompletion callback)
		{
			if (result == null)
			{
				throw Error.InvalidOperation(SRResources.InvalidNullAsyncResult, new object[0]);
			}
			callback = null;
			if (this._checkSyncValidationFunc != null)
			{
				if (!this._checkSyncValidationFunc(result))
				{
					return false;
				}
			}
			else if (!result.CompletedSynchronously)
			{
				return false;
			}
			callback = this.GetNextCompletion();
			if (callback == null)
			{
				AsyncResult.ThrowInvalidAsyncResult("Only call Check/SyncContinue once per async operation (once per PrepareAsyncCompletion).");
			}
			return true;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000050BC File Offset: 0x000032BC
		private AsyncResult.AsyncCompletion GetNextCompletion()
		{
			AsyncResult.AsyncCompletion nextAsyncCompletion = this._nextAsyncCompletion;
			this._nextAsyncCompletion = null;
			return nextAsyncCompletion;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000050D8 File Offset: 0x000032D8
		protected static void ThrowInvalidAsyncResult(IAsyncResult result)
		{
			if (result == null)
			{
				throw Error.ArgumentNull("result");
			}
			throw Error.InvalidOperation(SRResources.InvalidAsyncResultImplementation, new object[]
			{
				result.GetType()
			});
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005110 File Offset: 0x00003310
		protected static void ThrowInvalidAsyncResult(string debugText)
		{
			string invalidAsyncResultImplementationGeneric = SRResources.InvalidAsyncResultImplementationGeneric;
			throw Error.InvalidOperation(invalidAsyncResultImplementationGeneric, new object[0]);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005134 File Offset: 0x00003334
		protected static TAsyncResult End<TAsyncResult>(IAsyncResult result) where TAsyncResult : AsyncResult
		{
			if (result == null)
			{
				throw Error.ArgumentNull("result");
			}
			TAsyncResult tasyncResult = result as TAsyncResult;
			if (tasyncResult == null)
			{
				throw Error.Argument("result", SRResources.InvalidAsyncResult, new object[0]);
			}
			if (tasyncResult._endCalled)
			{
				throw Error.InvalidOperation(SRResources.AsyncResultAlreadyEnded, new object[0]);
			}
			tasyncResult._endCalled = true;
			if (!tasyncResult._isCompleted)
			{
				tasyncResult.AsyncWaitHandle.WaitOne();
			}
			if (tasyncResult._manualResetEvent != null)
			{
				tasyncResult._manualResetEvent.Close();
			}
			if (tasyncResult._exception != null)
			{
				throw tasyncResult._exception;
			}
			return tasyncResult;
		}

		// Token: 0x0400001D RID: 29
		private static AsyncCallback _asyncCompletionWrapperCallback;

		// Token: 0x0400001E RID: 30
		private readonly AsyncCallback _completionCallback;

		// Token: 0x0400001F RID: 31
		private bool _completedSynchronously;

		// Token: 0x04000020 RID: 32
		private bool _endCalled;

		// Token: 0x04000021 RID: 33
		private Exception _exception;

		// Token: 0x04000022 RID: 34
		private bool _isCompleted;

		// Token: 0x04000023 RID: 35
		private AsyncResult.AsyncCompletion _nextAsyncCompletion;

		// Token: 0x04000024 RID: 36
		private readonly object _state;

		// Token: 0x04000025 RID: 37
		private Action _beforePrepareAsyncCompletionAction;

		// Token: 0x04000026 RID: 38
		private Func<IAsyncResult, bool> _checkSyncValidationFunc;

		// Token: 0x04000027 RID: 39
		private ManualResetEvent _manualResetEvent;

		// Token: 0x04000028 RID: 40
		private readonly object _manualResetEventLock = new object();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000EC RID: 236
		protected delegate bool AsyncCompletion(IAsyncResult result);
	}
}
