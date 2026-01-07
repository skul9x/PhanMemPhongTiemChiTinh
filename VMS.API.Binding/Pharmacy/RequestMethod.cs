using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace VMS.API.Binding.Pharmacy
{
	// Token: 0x02000017 RID: 23
	[DataContract(Name = "RequestMethod", Namespace = "http://schemas.datacontract.org/2004/07/VMS.Viettel.Pharmacy.Model")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	public enum RequestMethod
	{
		// Token: 0x040000A2 RID: 162
		[EnumMember]
		GET = 1,
		// Token: 0x040000A3 RID: 163
		[EnumMember]
		POST,
		// Token: 0x040000A4 RID: 164
		[EnumMember]
		PUT,
		// Token: 0x040000A5 RID: 165
		[EnumMember]
		DELETE
	}
}
