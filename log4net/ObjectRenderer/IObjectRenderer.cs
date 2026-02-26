using System;
using System.IO;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000B5 RID: 181
	public interface IObjectRenderer
	{
		// Token: 0x06000512 RID: 1298
		void RenderObject(RendererMap rendererMap, object obj, TextWriter writer);
	}
}
