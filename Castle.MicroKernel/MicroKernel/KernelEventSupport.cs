using System;
using System.ComponentModel;
using System.Runtime.Serialization;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public abstract class KernelEventSupport : MarshalByRefObject, IKernelEvents, ISerializable
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0000A6BF File Offset: 0x000096BF
		public KernelEventSupport()
		{
			this.events = new EventHandlerList();
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000A6D2 File Offset: 0x000096D2
		public KernelEventSupport(SerializationInfo info, StreamingContext context)
		{
			this.events = new EventHandlerList();
			this.events[KernelEventSupport.HandlerRegisteredEvent] = (Delegate)info.GetValue("HandlerRegisteredEvent", typeof(Delegate));
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000A70F File Offset: 0x0000970F
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060002EB RID: 747 RVA: 0x0000A712 File Offset: 0x00009712
		// (remove) Token: 0x060002EC RID: 748 RVA: 0x0000A725 File Offset: 0x00009725
		public event HandlerDelegate HandlerRegistered
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.HandlerRegisteredEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.HandlerRegisteredEvent, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060002ED RID: 749 RVA: 0x0000A738 File Offset: 0x00009738
		// (remove) Token: 0x060002EE RID: 750 RVA: 0x0000A74B File Offset: 0x0000974B
		public event ComponentDataDelegate ComponentRegistered
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.ComponentRegisteredEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.ComponentRegisteredEvent, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060002EF RID: 751 RVA: 0x0000A75E File Offset: 0x0000975E
		// (remove) Token: 0x060002F0 RID: 752 RVA: 0x0000A771 File Offset: 0x00009771
		public event ComponentDataDelegate ComponentUnregistered
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.ComponentUnregisteredEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.ComponentUnregisteredEvent, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060002F1 RID: 753 RVA: 0x0000A784 File Offset: 0x00009784
		// (remove) Token: 0x060002F2 RID: 754 RVA: 0x0000A797 File Offset: 0x00009797
		public event ComponentInstanceDelegate ComponentCreated
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.ComponentCreatedEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.ComponentCreatedEvent, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060002F3 RID: 755 RVA: 0x0000A7AA File Offset: 0x000097AA
		// (remove) Token: 0x060002F4 RID: 756 RVA: 0x0000A7BD File Offset: 0x000097BD
		public event ComponentInstanceDelegate ComponentDestroyed
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.ComponentDestroyedEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.ComponentDestroyedEvent, value);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060002F5 RID: 757 RVA: 0x0000A7D0 File Offset: 0x000097D0
		// (remove) Token: 0x060002F6 RID: 758 RVA: 0x0000A7E3 File Offset: 0x000097E3
		public event EventHandler AddedAsChildKernel
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.AddedAsChildKernelEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.AddedAsChildKernelEvent, value);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060002F7 RID: 759 RVA: 0x0000A7F6 File Offset: 0x000097F6
		// (remove) Token: 0x060002F8 RID: 760 RVA: 0x0000A809 File Offset: 0x00009809
		public event EventHandler RemovedAsChildKernel
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.RemovedAsChildKernelEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.RemovedAsChildKernelEvent, value);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060002F9 RID: 761 RVA: 0x0000A81C File Offset: 0x0000981C
		// (remove) Token: 0x060002FA RID: 762 RVA: 0x0000A82F File Offset: 0x0000982F
		public event ComponentModelDelegate ComponentModelCreated
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.ComponentModelCreatedEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.ComponentModelCreatedEvent, value);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060002FB RID: 763 RVA: 0x0000A842 File Offset: 0x00009842
		// (remove) Token: 0x060002FC RID: 764 RVA: 0x0000A855 File Offset: 0x00009855
		public event DependencyDelegate DependencyResolving
		{
			add
			{
				this.events.AddHandler(KernelEventSupport.DependencyResolvingEvent, value);
			}
			remove
			{
				this.events.RemoveHandler(KernelEventSupport.DependencyResolvingEvent, value);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000A868 File Offset: 0x00009868
		protected virtual void RaiseComponentRegistered(string key, IHandler handler)
		{
			ComponentDataDelegate componentDataDelegate = (ComponentDataDelegate)this.events[KernelEventSupport.ComponentRegisteredEvent];
			if (componentDataDelegate != null)
			{
				componentDataDelegate(key, handler);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000A898 File Offset: 0x00009898
		protected virtual void RaiseComponentUnregistered(string key, IHandler handler)
		{
			ComponentDataDelegate componentDataDelegate = (ComponentDataDelegate)this.events[KernelEventSupport.ComponentUnregisteredEvent];
			if (componentDataDelegate != null)
			{
				componentDataDelegate(key, handler);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000A8C8 File Offset: 0x000098C8
		public virtual void RaiseComponentCreated(ComponentModel model, object instance)
		{
			ComponentInstanceDelegate componentInstanceDelegate = (ComponentInstanceDelegate)this.events[KernelEventSupport.ComponentCreatedEvent];
			if (componentInstanceDelegate != null)
			{
				componentInstanceDelegate(model, instance);
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000A8F8 File Offset: 0x000098F8
		public virtual void RaiseComponentDestroyed(ComponentModel model, object instance)
		{
			ComponentInstanceDelegate componentInstanceDelegate = (ComponentInstanceDelegate)this.events[KernelEventSupport.ComponentDestroyedEvent];
			if (componentInstanceDelegate != null)
			{
				componentInstanceDelegate(model, instance);
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000A928 File Offset: 0x00009928
		protected virtual void RaiseAddedAsChildKernel()
		{
			EventHandler eventHandler = (EventHandler)this.events[KernelEventSupport.AddedAsChildKernelEvent];
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000A95C File Offset: 0x0000995C
		protected virtual void RaiseRemovedAsChildKernel()
		{
			EventHandler eventHandler = (EventHandler)this.events[KernelEventSupport.RemovedAsChildKernelEvent];
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000A990 File Offset: 0x00009990
		protected virtual void RaiseComponentModelCreated(ComponentModel model)
		{
			ComponentModelDelegate componentModelDelegate = (ComponentModelDelegate)this.events[KernelEventSupport.ComponentModelCreatedEvent];
			if (componentModelDelegate != null)
			{
				componentModelDelegate(model);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000A9C0 File Offset: 0x000099C0
		public virtual void RaiseHandlerRegistered(IHandler handler)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				HandlerDelegate handlerDelegate = (HandlerDelegate)this.events[KernelEventSupport.HandlerRegisteredEvent];
				if (handlerDelegate != null)
				{
					handlerDelegate(handler, ref flag);
				}
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000A9F8 File Offset: 0x000099F8
		protected virtual void RaiseDependencyResolving(ComponentModel client, DependencyModel model, object dependency)
		{
			DependencyDelegate dependencyDelegate = (DependencyDelegate)this.events[KernelEventSupport.DependencyResolvingEvent];
			if (dependencyDelegate != null)
			{
				dependencyDelegate(client, model, dependency);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000AA27 File Offset: 0x00009A27
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("HandlerRegisteredEvent", this.events[KernelEventSupport.HandlerRegisteredEvent]);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000AA44 File Offset: 0x00009A44
		// Note: this type is marked as 'beforefieldinit'.
		static KernelEventSupport()
		{
			KernelEventSupport.HandlerRegisteredEvent = new object();
			KernelEventSupport.ComponentRegisteredEvent = new object();
			KernelEventSupport.ComponentUnregisteredEvent = new object();
			KernelEventSupport.ComponentCreatedEvent = new object();
			KernelEventSupport.ComponentDestroyedEvent = new object();
			KernelEventSupport.AddedAsChildKernelEvent = new object();
			KernelEventSupport.ComponentModelCreatedEvent = new object();
			KernelEventSupport.DependencyResolvingEvent = new object();
			KernelEventSupport.RemovedAsChildKernelEvent = new object();
		}

		// Token: 0x040000A8 RID: 168
		[NonSerialized]
		private EventHandlerList events;
	}
}
