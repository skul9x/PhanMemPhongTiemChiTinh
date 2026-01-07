using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using RestSharp.Serializers;

namespace RestSharp
{
	// Token: 0x0200003E RID: 62
	public interface IRestRequest
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000313 RID: 787
		// (set) Token: 0x06000314 RID: 788
		bool AlwaysMultipartFormData { get; set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000315 RID: 789
		// (set) Token: 0x06000316 RID: 790
		ISerializer JsonSerializer { get; set; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000317 RID: 791
		// (set) Token: 0x06000318 RID: 792
		ISerializer XmlSerializer { get; set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000319 RID: 793
		// (set) Token: 0x0600031A RID: 794
		Action<Stream> ResponseWriter { get; set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600031B RID: 795
		List<Parameter> Parameters { get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600031C RID: 796
		List<FileParameter> Files { get; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600031D RID: 797
		// (set) Token: 0x0600031E RID: 798
		Method Method { get; set; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600031F RID: 799
		// (set) Token: 0x06000320 RID: 800
		string Resource { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000321 RID: 801
		// (set) Token: 0x06000322 RID: 802
		DataFormat RequestFormat { get; set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000323 RID: 803
		// (set) Token: 0x06000324 RID: 804
		string RootElement { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000325 RID: 805
		// (set) Token: 0x06000326 RID: 806
		string DateFormat { get; set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000327 RID: 807
		// (set) Token: 0x06000328 RID: 808
		string XmlNamespace { get; set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000329 RID: 809
		// (set) Token: 0x0600032A RID: 810
		ICredentials Credentials { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600032B RID: 811
		// (set) Token: 0x0600032C RID: 812
		int Timeout { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600032D RID: 813
		// (set) Token: 0x0600032E RID: 814
		int ReadWriteTimeout { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600032F RID: 815
		int Attempts { get; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000330 RID: 816
		// (set) Token: 0x06000331 RID: 817
		bool UseDefaultCredentials { get; set; }

		// Token: 0x06000332 RID: 818
		IRestRequest AddFile(string name, string path, string contentType = null);

		// Token: 0x06000333 RID: 819
		IRestRequest AddFile(string name, byte[] bytes, string fileName, string contentType = null);

		// Token: 0x06000334 RID: 820
		IRestRequest AddFile(string name, Action<Stream> writer, string fileName, string contentType = null);

		// Token: 0x06000335 RID: 821
		IRestRequest AddFileBytes(string name, byte[] bytes, string filename, string contentType = "application/x-gzip");

		// Token: 0x06000336 RID: 822
		IRestRequest AddBody(object obj, string xmlNamespace);

		// Token: 0x06000337 RID: 823
		IRestRequest AddBody(object obj);

		// Token: 0x06000338 RID: 824
		IRestRequest AddJsonBody(object obj);

		// Token: 0x06000339 RID: 825
		IRestRequest AddXmlBody(object obj);

		// Token: 0x0600033A RID: 826
		IRestRequest AddXmlBody(object obj, string xmlNamespace);

		// Token: 0x0600033B RID: 827
		IRestRequest AddObject(object obj, params string[] includedProperties);

		// Token: 0x0600033C RID: 828
		IRestRequest AddObject(object obj);

		// Token: 0x0600033D RID: 829
		IRestRequest AddParameter(Parameter p);

		// Token: 0x0600033E RID: 830
		IRestRequest AddParameter(string name, object value);

		// Token: 0x0600033F RID: 831
		IRestRequest AddParameter(string name, object value, ParameterType type);

		// Token: 0x06000340 RID: 832
		IRestRequest AddParameter(string name, object value, string contentType, ParameterType type);

		// Token: 0x06000341 RID: 833
		IRestRequest AddHeader(string name, string value);

		// Token: 0x06000342 RID: 834
		IRestRequest AddCookie(string name, string value);

		// Token: 0x06000343 RID: 835
		IRestRequest AddUrlSegment(string name, string value);

		// Token: 0x06000344 RID: 836
		IRestRequest AddQueryParameter(string name, string value);

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000345 RID: 837
		// (set) Token: 0x06000346 RID: 838
		Action<IRestResponse> OnBeforeDeserialization { get; set; }

		// Token: 0x06000347 RID: 839
		void IncreaseNumAttempts();
	}
}
