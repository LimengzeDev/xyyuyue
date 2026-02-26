using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000112 RID: 274
	public sealed class ThreadContextStack : IFixingRequired
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x0002000D File Offset: 0x0001E20D
		internal ThreadContextStack()
		{
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00020024 File Offset: 0x0001E224
		public int Count
		{
			get
			{
				return this.m_stack.Count;
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00020041 File Offset: 0x0001E241
		public void Clear()
		{
			this.m_stack.Clear();
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00020050 File Offset: 0x0001E250
		public string Pop()
		{
			Stack stack = this.m_stack;
			string result;
			if (stack.Count > 0)
			{
				result = ((ThreadContextStack.StackFrame)stack.Pop()).Message;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00020094 File Offset: 0x0001E294
		public IDisposable Push(string message)
		{
			Stack stack = this.m_stack;
			stack.Push(new ThreadContextStack.StackFrame(message, (stack.Count > 0) ? ((ThreadContextStack.StackFrame)stack.Peek()) : null));
			return new ThreadContextStack.AutoPopStackFrame(stack, stack.Count - 1);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000200E4 File Offset: 0x0001E2E4
		internal string GetFullMessage()
		{
			Stack stack = this.m_stack;
			string result;
			if (stack.Count > 0)
			{
				result = ((ThreadContextStack.StackFrame)stack.Peek()).FullMessage;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00020124 File Offset: 0x0001E324
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0002013C File Offset: 0x0001E33C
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

		// Token: 0x06000811 RID: 2065 RVA: 0x00020148 File Offset: 0x0001E348
		public override string ToString()
		{
			return this.GetFullMessage();
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00020160 File Offset: 0x0001E360
		object IFixingRequired.GetFixedObject()
		{
			return this.GetFullMessage();
		}

		// Token: 0x040002F1 RID: 753
		private Stack m_stack = new Stack();

		// Token: 0x02000113 RID: 275
		private sealed class StackFrame
		{
			// Token: 0x06000813 RID: 2067 RVA: 0x00020178 File Offset: 0x0001E378
			internal StackFrame(string message, ThreadContextStack.StackFrame parent)
			{
				this.m_message = message;
				this.m_parent = parent;
				if (parent == null)
				{
					this.m_fullMessage = message;
				}
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x06000814 RID: 2068 RVA: 0x000201B8 File Offset: 0x0001E3B8
			internal string Message
			{
				get
				{
					return this.m_message;
				}
			}

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x06000815 RID: 2069 RVA: 0x000201D0 File Offset: 0x0001E3D0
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

			// Token: 0x040002F2 RID: 754
			private readonly string m_message;

			// Token: 0x040002F3 RID: 755
			private readonly ThreadContextStack.StackFrame m_parent;

			// Token: 0x040002F4 RID: 756
			private string m_fullMessage = null;
		}

		// Token: 0x02000114 RID: 276
		private struct AutoPopStackFrame : IDisposable
		{
			// Token: 0x06000816 RID: 2070 RVA: 0x00020223 File Offset: 0x0001E423
			internal AutoPopStackFrame(Stack frameStack, int frameDepth)
			{
				this.m_frameStack = frameStack;
				this.m_frameDepth = frameDepth;
			}

			// Token: 0x06000817 RID: 2071 RVA: 0x00020234 File Offset: 0x0001E434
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

			// Token: 0x040002F5 RID: 757
			private Stack m_frameStack;

			// Token: 0x040002F6 RID: 758
			private int m_frameDepth;
		}
	}
}
