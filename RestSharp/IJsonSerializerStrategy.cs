using System;
using System.CodeDom.Compiler;

namespace RestSharp
{
	// Token: 0x02000056 RID: 86
	[GeneratedCode("simple-json", "1.0.0")]
	public interface IJsonSerializerStrategy
	{
		// Token: 0x0600050B RID: 1291
		bool TrySerializeNonPrimitiveObject(object input, out object output);

		// Token: 0x0600050C RID: 1292
		object DeserializeObject(object value, Type type);
	}
}
