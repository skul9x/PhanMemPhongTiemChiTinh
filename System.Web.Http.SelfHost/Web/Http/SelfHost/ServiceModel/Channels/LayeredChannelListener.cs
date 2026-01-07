using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x02000015 RID: 21
	internal abstract class LayeredChannelListener<TChannel> : ChannelListenerBase<TChannel> where TChannel : class, IChannel
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00004AB0 File Offset: 0x00002CB0
		protected LayeredChannelListener(bool sharedInnerListener, IDefaultCommunicationTimeouts timeouts, IChannelListener innerChannelListener) : base(timeouts)
		{
			this._sharedInnerListener = sharedInnerListener;
			this._innerChannelListener = innerChannelListener;
			this._onInnerListenerFaulted = new EventHandler(this.OnInnerListenerFaulted);
			if (this._innerChannelListener != null)
			{
				this._innerChannelListener.Faulted += this._onInnerListenerFaulted;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004AFD File Offset: 0x00002CFD
		protected LayeredChannelListener(bool sharedInnerListener, IDefaultCommunicationTimeouts timeouts) : this(sharedInnerListener, timeouts, null)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004B08 File Offset: 0x00002D08
		protected LayeredChannelListener(bool sharedInnerListener) : this(sharedInnerListener, null, null)
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004B13 File Offset: 0x00002D13
		protected LayeredChannelListener(IDefaultCommunicationTimeouts timeouts, IChannelListener innerChannelListener) : this(false, timeouts, innerChannelListener)
		{
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00004B1E File Offset: 0x00002D1E
		public override Uri Uri
		{
			get
			{
				return this.GetInnerListenerSnapshot().Uri;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004B2B File Offset: 0x00002D2B
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004B34 File Offset: 0x00002D34
		internal virtual IChannelListener InnerChannelListener
		{
			get
			{
				return this._innerChannelListener;
			}
			set
			{
				lock (base.ThisLock)
				{
					base.ThrowIfDisposedOrImmutable();
					if (this._innerChannelListener != null)
					{
						this._innerChannelListener.Faulted -= this._onInnerListenerFaulted;
					}
					this._innerChannelListener = value;
					if (this._innerChannelListener != null)
					{
						this._innerChannelListener.Faulted += this._onInnerListenerFaulted;
					}
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004BB0 File Offset: 0x00002DB0
		internal bool SharedInnerListener
		{
			get
			{
				return this._sharedInnerListener;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004BB8 File Offset: 0x00002DB8
		public override T GetProperty<T>()
		{
			T property = base.GetProperty<T>();
			if (property != null)
			{
				return property;
			}
			IChannelListener innerChannelListener = this.InnerChannelListener;
			if (innerChannelListener != null)
			{
				return innerChannelListener.GetProperty<T>();
			}
			return default(T);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004BF0 File Offset: 0x00002DF0
		internal void ThrowIfInnerListenerNotSet()
		{
			if (this.InnerChannelListener == null)
			{
				throw Error.InvalidOperation(SRResources.InnerListenerFactoryNotSet, new object[]
				{
					base.GetType().ToString()
				});
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004C28 File Offset: 0x00002E28
		internal IChannelListener GetInnerListenerSnapshot()
		{
			IChannelListener innerChannelListener = this.InnerChannelListener;
			if (innerChannelListener == null)
			{
				throw Error.InvalidOperation(SRResources.InnerListenerFactoryNotSet, new object[]
				{
					base.GetType().ToString()
				});
			}
			return innerChannelListener;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004C61 File Offset: 0x00002E61
		protected override void OnOpening()
		{
			base.OnOpening();
			this.ThrowIfInnerListenerNotSet();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004C6F File Offset: 0x00002E6F
		protected override void OnOpen(TimeSpan timeout)
		{
			if (this.InnerChannelListener != null && !this._sharedInnerListener)
			{
				this.InnerChannelListener.Open(timeout);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004C8D File Offset: 0x00002E8D
		protected override void OnEndOpen(IAsyncResult result)
		{
			LayeredChannelListener<TChannel>.OpenAsyncResult.End(result);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004C95 File Offset: 0x00002E95
		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return new LayeredChannelListener<TChannel>.OpenAsyncResult(this.InnerChannelListener, this._sharedInnerListener, timeout, callback, state);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004CAB File Offset: 0x00002EAB
		protected override void OnClose(TimeSpan timeout)
		{
			this.OnCloseOrAbort();
			if (this.InnerChannelListener != null && !this._sharedInnerListener)
			{
				this.InnerChannelListener.Close(timeout);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004CCF File Offset: 0x00002ECF
		protected override void OnEndClose(IAsyncResult result)
		{
			LayeredChannelListener<TChannel>.CloseAsyncResult.End(result);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004CD7 File Offset: 0x00002ED7
		protected override IAsyncResult OnBeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			this.OnCloseOrAbort();
			return new LayeredChannelListener<TChannel>.CloseAsyncResult(this.InnerChannelListener, this._sharedInnerListener, timeout, callback, state);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004CF4 File Offset: 0x00002EF4
		protected override void OnAbort()
		{
			lock (base.ThisLock)
			{
				this.OnCloseOrAbort();
			}
			IChannelListener innerChannelListener = this.InnerChannelListener;
			if (innerChannelListener != null && !this._sharedInnerListener)
			{
				innerChannelListener.Abort();
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004D4C File Offset: 0x00002F4C
		private void OnInnerListenerFaulted(object sender, EventArgs e)
		{
			base.Fault();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004D54 File Offset: 0x00002F54
		private void OnCloseOrAbort()
		{
			IChannelListener innerChannelListener = this.InnerChannelListener;
			if (innerChannelListener != null)
			{
				innerChannelListener.Faulted -= this._onInnerListenerFaulted;
			}
		}

		// Token: 0x0400001A RID: 26
		private IChannelListener _innerChannelListener;

		// Token: 0x0400001B RID: 27
		private bool _sharedInnerListener;

		// Token: 0x0400001C RID: 28
		private EventHandler _onInnerListenerFaulted;

		// Token: 0x02000018 RID: 24
		private class CloseAsyncResult : AsyncResult
		{
			// Token: 0x060000EF RID: 239 RVA: 0x000051FC File Offset: 0x000033FC
			public CloseAsyncResult(ICommunicationObject communicationObject, bool sharedInnerListener, TimeSpan timeout, AsyncCallback callback, object state) : base(callback, state)
			{
				this._communicationObject = communicationObject;
				if (this._communicationObject == null || sharedInnerListener)
				{
					base.Complete(true);
					return;
				}
				IAsyncResult asyncResult = this._communicationObject.BeginClose(timeout, LayeredChannelListener<TChannel>.CloseAsyncResult._onCloseComplete, this);
				if (asyncResult.CompletedSynchronously)
				{
					this._communicationObject.EndClose(asyncResult);
					base.Complete(true);
				}
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x0000525B File Offset: 0x0000345B
			public static void End(IAsyncResult result)
			{
				AsyncResult.End<LayeredChannelListener<TChannel>.CloseAsyncResult>(result);
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00005264 File Offset: 0x00003464
			private static void OnCloseComplete(IAsyncResult result)
			{
				if (result.CompletedSynchronously)
				{
					return;
				}
				LayeredChannelListener<TChannel>.CloseAsyncResult closeAsyncResult = (LayeredChannelListener<TChannel>.CloseAsyncResult)result.AsyncState;
				Exception error = null;
				try
				{
					closeAsyncResult._communicationObject.EndClose(result);
				}
				catch (Exception ex)
				{
					error = ex;
				}
				closeAsyncResult.Complete(false, error);
			}

			// Token: 0x0400002B RID: 43
			private static AsyncCallback _onCloseComplete = new AsyncCallback(LayeredChannelListener<TChannel>.CloseAsyncResult.OnCloseComplete);

			// Token: 0x0400002C RID: 44
			private ICommunicationObject _communicationObject;
		}

		// Token: 0x02000019 RID: 25
		private class OpenAsyncResult : AsyncResult
		{
			// Token: 0x060000F3 RID: 243 RVA: 0x000052C8 File Offset: 0x000034C8
			public OpenAsyncResult(ICommunicationObject communicationObject, bool sharedInnerListener, TimeSpan timeout, AsyncCallback callback, object state) : base(callback, state)
			{
				this._communicationObject = communicationObject;
				if (this._communicationObject == null || sharedInnerListener)
				{
					base.Complete(true);
					return;
				}
				IAsyncResult asyncResult = this._communicationObject.BeginOpen(timeout, LayeredChannelListener<TChannel>.OpenAsyncResult._onOpenComplete, this);
				if (asyncResult.CompletedSynchronously)
				{
					this._communicationObject.EndOpen(asyncResult);
					base.Complete(true);
				}
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x00005327 File Offset: 0x00003527
			public static void End(IAsyncResult result)
			{
				AsyncResult.End<LayeredChannelListener<TChannel>.OpenAsyncResult>(result);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00005330 File Offset: 0x00003530
			private static void OnOpenComplete(IAsyncResult result)
			{
				if (result.CompletedSynchronously)
				{
					return;
				}
				LayeredChannelListener<TChannel>.OpenAsyncResult openAsyncResult = (LayeredChannelListener<TChannel>.OpenAsyncResult)result.AsyncState;
				Exception error = null;
				try
				{
					openAsyncResult._communicationObject.EndOpen(result);
				}
				catch (Exception ex)
				{
					error = ex;
				}
				openAsyncResult.Complete(false, error);
			}

			// Token: 0x0400002D RID: 45
			private static AsyncCallback _onOpenComplete = new AsyncCallback(LayeredChannelListener<TChannel>.OpenAsyncResult.OnOpenComplete);

			// Token: 0x0400002E RID: 46
			private ICommunicationObject _communicationObject;
		}
	}
}
