using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020001DE RID: 478
	[__Instrument]
	[DebuggerNonUserCode]
	public struct StubDelegateMap
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x0000A474 File Offset: 0x00008674
		private StubDelegateMap(StubDelegateMap.State state, object items)
		{
			this.state = state;
			this.items = items;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0000A484 File Offset: 0x00008684
		public bool TryGetValue<TDelegate>(out TDelegate @delegate)
		{
			switch (this.state)
			{
			case StubDelegateMap.State.One:
				if (typeof(TDelegate) == this.items.GetType())
				{
					@delegate = (TDelegate)((object)this.items);
					return true;
				}
				break;
			case StubDelegateMap.State.Dictionary:
			{
				Dictionary<object, Delegate> dictionary = (Dictionary<object, Delegate>)this.items;
				Delegate delegate2;
				if (dictionary.TryGetValue(typeof(TDelegate), out delegate2))
				{
					@delegate = (TDelegate)((object)delegate2);
					return true;
				}
				break;
			}
			}
			@delegate = default(TDelegate);
			return false;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0000A50A File Offset: 0x0000870A
		private static StubDelegateMap One(Delegate @delegate)
		{
			if (@delegate == null)
			{
				throw new ArgumentNullException("delegate");
			}
			return new StubDelegateMap(StubDelegateMap.State.One, @delegate);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0000A524 File Offset: 0x00008724
		public static StubDelegateMap Concat(StubDelegateMap dictionary, Delegate @delegate)
		{
			if (@delegate == null)
			{
				throw new ArgumentNullException("delegate");
			}
			switch (dictionary.state)
			{
			case StubDelegateMap.State.Empty:
				return StubDelegateMap.One(@delegate);
			case StubDelegateMap.State.One:
				return new StubDelegateMap(StubDelegateMap.State.Dictionary, new Dictionary<object, Delegate>(2)
				{
					{
						dictionary.items.GetType(),
						(Delegate)dictionary.items
					},
					{
						@delegate.GetType(),
						@delegate
					}
				});
			default:
			{
				Dictionary<object, Delegate> dictionary2 = (Dictionary<object, Delegate>)dictionary.items;
				return new StubDelegateMap(StubDelegateMap.State.Dictionary, new Dictionary<object, Delegate>(dictionary2)
				{
					{
						@delegate.GetType(),
						@delegate
					}
				});
			}
			}
		}

		// Token: 0x04000084 RID: 132
		private readonly object items;

		// Token: 0x04000085 RID: 133
		private readonly StubDelegateMap.State state;

		// Token: 0x020001DF RID: 479
		private enum State
		{
			// Token: 0x04000087 RID: 135
			Empty,
			// Token: 0x04000088 RID: 136
			One,
			// Token: 0x04000089 RID: 137
			Dictionary
		}
	}
}
