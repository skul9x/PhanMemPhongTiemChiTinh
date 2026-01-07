using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace RestSharp
{
	// Token: 0x02000043 RID: 67
	public static class RestClientExtensions
	{
		// Token: 0x060003CE RID: 974 RVA: 0x0000C00C File Offset: 0x0000A20C
		public static RestRequestAsyncHandle ExecuteAsync(this IRestClient client, IRestRequest request, Action<IRestResponse> callback)
		{
			return client.ExecuteAsync(request, delegate(IRestResponse response, RestRequestAsyncHandle handle)
			{
				callback(response);
			});
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000C050 File Offset: 0x0000A250
		public static RestRequestAsyncHandle ExecuteAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>> callback) where T : new()
		{
			return client.ExecuteAsync<T>(request, delegate(IRestResponse<T> response, RestRequestAsyncHandle asyncHandle)
			{
				callback(response);
			});
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000C07D File Offset: 0x0000A27D
		public static RestRequestAsyncHandle GetAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.GET;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000C08E File Offset: 0x0000A28E
		public static RestRequestAsyncHandle PostAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.POST;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000C09F File Offset: 0x0000A29F
		public static RestRequestAsyncHandle PutAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.PUT;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public static RestRequestAsyncHandle HeadAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.HEAD;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000C0C1 File Offset: 0x0000A2C1
		public static RestRequestAsyncHandle OptionsAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.OPTIONS;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000C0D2 File Offset: 0x0000A2D2
		public static RestRequestAsyncHandle PatchAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.PATCH;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000C0E3 File Offset: 0x0000A2E3
		public static RestRequestAsyncHandle DeleteAsync<T>(this IRestClient client, IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback) where T : new()
		{
			request.Method = Method.DELETE;
			return client.ExecuteAsync<T>(request, callback);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		public static RestRequestAsyncHandle GetAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.GET;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000C105 File Offset: 0x0000A305
		public static RestRequestAsyncHandle PostAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.POST;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000C116 File Offset: 0x0000A316
		public static RestRequestAsyncHandle PutAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.PUT;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000C127 File Offset: 0x0000A327
		public static RestRequestAsyncHandle HeadAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.HEAD;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000C138 File Offset: 0x0000A338
		public static RestRequestAsyncHandle OptionsAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.OPTIONS;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000C149 File Offset: 0x0000A349
		public static RestRequestAsyncHandle PatchAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.PATCH;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000C15A File Offset: 0x0000A35A
		public static RestRequestAsyncHandle DeleteAsync(this IRestClient client, IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
		{
			request.Method = Method.DELETE;
			return client.ExecuteAsync(request, callback);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000C16C File Offset: 0x0000A36C
		[return: Dynamic(new bool[]
		{
			false,
			true
		})]
		public static RestResponse<dynamic> ExecuteDynamic(this IRestClient client, IRestRequest request)
		{
			IRestResponse<object> restResponse = client.Execute<object>(request);
			RestResponse<object> restResponse2 = (RestResponse<object>)restResponse;
			object data = SimpleJson.DeserializeObject(restResponse.Content);
			restResponse2.Data = data;
			return restResponse2;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000C1A9 File Offset: 0x0000A3A9
		public static Task<T> GetTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			return client.ExecuteGetTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public static Task<T> PostTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			return client.ExecutePostTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000C1F7 File Offset: 0x0000A3F7
		public static Task<T> PutTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.PUT;
			return client.ExecuteTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000C225 File Offset: 0x0000A425
		public static Task<T> HeadTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.HEAD;
			return client.ExecuteTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000C253 File Offset: 0x0000A453
		public static Task<T> OptionsTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.OPTIONS;
			return client.ExecuteTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000C281 File Offset: 0x0000A481
		public static Task<T> PatchTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.PATCH;
			return client.ExecuteTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000C2AF File Offset: 0x0000A4AF
		public static Task<T> DeleteTaskAsync<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.DELETE;
			return client.ExecuteTaskAsync<T>(request).ContinueWith<T>((Task<IRestResponse<T>> x) => x.Result.Data);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		public static IRestResponse<T> Get<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.GET;
			return client.Execute<T>(request);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000C2E0 File Offset: 0x0000A4E0
		public static IRestResponse<T> Post<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.POST;
			return client.Execute<T>(request);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		public static IRestResponse<T> Put<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.PUT;
			return client.Execute<T>(request);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000C300 File Offset: 0x0000A500
		public static IRestResponse<T> Head<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.HEAD;
			return client.Execute<T>(request);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000C310 File Offset: 0x0000A510
		public static IRestResponse<T> Options<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.OPTIONS;
			return client.Execute<T>(request);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000C320 File Offset: 0x0000A520
		public static IRestResponse<T> Patch<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.PATCH;
			return client.Execute<T>(request);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000C330 File Offset: 0x0000A530
		public static IRestResponse<T> Delete<T>(this IRestClient client, IRestRequest request) where T : new()
		{
			request.Method = Method.DELETE;
			return client.Execute<T>(request);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000C340 File Offset: 0x0000A540
		public static IRestResponse Get(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.GET;
			return client.Execute(request);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000C350 File Offset: 0x0000A550
		public static IRestResponse Post(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.POST;
			return client.Execute(request);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000C360 File Offset: 0x0000A560
		public static IRestResponse Put(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.PUT;
			return client.Execute(request);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000C370 File Offset: 0x0000A570
		public static IRestResponse Head(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.HEAD;
			return client.Execute(request);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000C380 File Offset: 0x0000A580
		public static IRestResponse Options(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.OPTIONS;
			return client.Execute(request);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000C390 File Offset: 0x0000A590
		public static IRestResponse Patch(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.PATCH;
			return client.Execute(request);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000C3A0 File Offset: 0x0000A5A0
		public static IRestResponse Delete(this IRestClient client, IRestRequest request)
		{
			request.Method = Method.DELETE;
			return client.Execute(request);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000C3B0 File Offset: 0x0000A5B0
		public static void AddDefaultParameter(this IRestClient restClient, Parameter p)
		{
			if (p.Type == ParameterType.RequestBody)
			{
				throw new NotSupportedException("Cannot set request body from default headers. Use Request.AddBody() instead.");
			}
			restClient.DefaultParameters.Add(p);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		public static void RemoveDefaultParameter(this IRestClient restClient, string name)
		{
			Parameter parameter = restClient.DefaultParameters.SingleOrDefault((Parameter p) => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
			if (parameter != null)
			{
				restClient.DefaultParameters.Remove(parameter);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000C434 File Offset: 0x0000A634
		public static void AddDefaultParameter(this IRestClient restClient, string name, object value)
		{
			restClient.AddDefaultParameter(new Parameter
			{
				Name = name,
				Value = value,
				Type = ParameterType.GetOrPost
			});
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000C464 File Offset: 0x0000A664
		public static void AddDefaultParameter(this IRestClient restClient, string name, object value, ParameterType type)
		{
			restClient.AddDefaultParameter(new Parameter
			{
				Name = name,
				Value = value,
				Type = type
			});
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000C493 File Offset: 0x0000A693
		public static void AddDefaultHeader(this IRestClient restClient, string name, string value)
		{
			restClient.AddDefaultParameter(name, value, ParameterType.HttpHeader);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000C49E File Offset: 0x0000A69E
		public static void AddDefaultUrlSegment(this IRestClient restClient, string name, string value)
		{
			restClient.AddDefaultParameter(name, value, ParameterType.UrlSegment);
		}
	}
}
