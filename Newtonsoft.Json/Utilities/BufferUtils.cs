using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000056 RID: 86
	internal static class BufferUtils
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x00016DC3 File Offset: 0x00014FC3
		public static char[] RentBuffer(IArrayPool<char> bufferPool, int minSize)
		{
			if (bufferPool == null)
			{
				return new char[minSize];
			}
			return bufferPool.Rent(minSize);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00016DD6 File Offset: 0x00014FD6
		public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer)
		{
			if (bufferPool != null)
			{
				bufferPool.Return(buffer);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00016DE2 File Offset: 0x00014FE2
		public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer)
		{
			if (bufferPool == null)
			{
				return new char[size];
			}
			if (buffer != null)
			{
				bufferPool.Return(buffer);
			}
			return bufferPool.Rent(size);
		}
	}
}
