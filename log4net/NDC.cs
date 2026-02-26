using System;
using System.Collections;
using log4net.Util;

namespace log4net
{
	// Token: 0x0200011F RID: 287
	public sealed class NDC
	{
		// Token: 0x06000866 RID: 2150 RVA: 0x00020D99 File Offset: 0x0001EF99
		private NDC()
		{
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00020DA4 File Offset: 0x0001EFA4
		public static int Depth
		{
			get
			{
				return ThreadContext.Stacks["NDC"].Count;
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00020DCA File Offset: 0x0001EFCA
		public static void Clear()
		{
			ThreadContext.Stacks["NDC"].Clear();
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00020DE4 File Offset: 0x0001EFE4
		public static Stack CloneStack()
		{
			return ThreadContext.Stacks["NDC"].InternalStack;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00020E0A File Offset: 0x0001F00A
		public static void Inherit(Stack stack)
		{
			ThreadContext.Stacks["NDC"].InternalStack = stack;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00020E24 File Offset: 0x0001F024
		public static string Pop()
		{
			return ThreadContext.Stacks["NDC"].Pop();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00020E4C File Offset: 0x0001F04C
		public static IDisposable Push(string message)
		{
			return ThreadContext.Stacks["NDC"].Push(message);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00020E73 File Offset: 0x0001F073
		public static void Remove()
		{
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00020E78 File Offset: 0x0001F078
		public static void SetMaxDepth(int maxDepth)
		{
			if (maxDepth >= 0)
			{
				ThreadContextStack threadContextStack = ThreadContext.Stacks["NDC"];
				if (maxDepth == 0)
				{
					threadContextStack.Clear();
				}
				else
				{
					while (threadContextStack.Count > maxDepth)
					{
						threadContextStack.Pop();
					}
				}
			}
		}
	}
}
