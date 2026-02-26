using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000078 RID: 120
	public interface IReferenceResolver
	{
		// Token: 0x06000669 RID: 1641
		object ResolveReference(object context, string reference);

		// Token: 0x0600066A RID: 1642
		string GetReference(object context, object value);

		// Token: 0x0600066B RID: 1643
		bool IsReferenced(object context, object value);

		// Token: 0x0600066C RID: 1644
		void AddReference(object context, string reference, object value);
	}
}
