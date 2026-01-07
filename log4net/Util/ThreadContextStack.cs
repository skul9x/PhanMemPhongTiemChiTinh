using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000004 RID: 4
	public sealed class ThreadContextStack : IFixingRequired
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002190 File Offset: 0x00001190
		internal ThreadContextStack()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021A3 File Offset: 0x000011A3
		public int Count
		{
			get
			{
				return this.m_stack.Count;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021B0 File Offset: 0x000011B0
		public void Clear()
		{
			this.m_stack.Clear();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021C0 File Offset: 0x000011C0
		public string Pop()
		{
			Stack stack = this.m_stack;
			if (stack.Count > 0)
			{
				return ((ThreadContextStack.StackFrame)stack.Pop()).Message;
			}
			return "";
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021F4 File Offset: 0x000011F4
		public IDisposable Push(string message)
		{
			Stack stack = this.m_stack;
			stack.Push(new ThreadContextStack.StackFrame(message, (stack.Count > 0) ? ((ThreadContextStack.StackFrame)stack.Peek()) : null));
			return new ThreadContextStack.AutoPopStackFrame(stack, stack.Count - 1);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002240 File Offset: 0x00001240
		internal string GetFullMessage()
		{
			Stack stack = this.m_stack;
			if (stack.Count > 0)
			{
				return ((ThreadContextStack.StackFrame)stack.Peek()).FullMessage;
			}
			return null;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000226F File Offset: 0x0000126F
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002277 File Offset: 0x00001277
		internal Stack InternalStack
		{
			get
			{
				return this.m_stack;
			}
			set
			{
				this.m_stack = value;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002280 File Offset: 0x00001280
		public override string ToString()
		{
			return this.GetFullMessage();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002288 File Offset: 0x00001288
		object IFixingRequired.GetFixedObject()
		{
			return this.GetFullMessage();
		}

		// Token: 0x04000002 RID: 2
		private Stack m_stack = new Stack();

		// Token: 0x02000005 RID: 5
		private sealed class StackFrame
		{
			// Token: 0x0600000E RID: 14 RVA: 0x00002290 File Offset: 0x00001290
			internal StackFrame(string message, ThreadContextStack.StackFrame parent)
			{
				this.m_message = message;
				this.m_parent = parent;
				if (parent == null)
				{
					this.m_fullMessage = message;
				}
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600000F RID: 15 RVA: 0x000022B0 File Offset: 0x000012B0
			internal string Message
			{
				get
				{
					return this.m_message;
				}
			}

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000010 RID: 16 RVA: 0x000022B8 File Offset: 0x000012B8
			internal string FullMessage
			{
				get
				{
					if (this.m_fullMessage == null && this.m_parent != null)
					{
						this.m_fullMessage = this.m_parent.FullMessage + " " + this.m_message;
					}
					return this.m_fullMessage;
				}
			}

			// Token: 0x04000003 RID: 3
			private readonly string m_message;

			// Token: 0x04000004 RID: 4
			private readonly ThreadContextStack.StackFrame m_parent;

			// Token: 0x04000005 RID: 5
			private string m_fullMessage;
		}

		// Token: 0x02000006 RID: 6
		private struct AutoPopStackFrame : IDisposable
		{
			// Token: 0x06000011 RID: 17 RVA: 0x000022F1 File Offset: 0x000012F1
			internal AutoPopStackFrame(Stack frameStack, int frameDepth)
			{
				this.m_frameStack = frameStack;
				this.m_frameDepth = frameDepth;
			}

			// Token: 0x06000012 RID: 18 RVA: 0x00002301 File Offset: 0x00001301
			public void Dispose()
			{
				if (this.m_frameDepth >= 0 && this.m_frameStack != null)
				{
					while (this.m_frameStack.Count > this.m_frameDepth)
					{
						this.m_frameStack.Pop();
					}
				}
			}

			// Token: 0x04000006 RID: 6
			private Stack m_frameStack;

			// Token: 0x04000007 RID: 7
			private int m_frameDepth;
		}
	}
}
