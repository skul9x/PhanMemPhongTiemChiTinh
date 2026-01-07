using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace NLog.Internal
{
	/// <summary>
	/// Various helper methods for accessing state of ASP application.
	/// </summary>
	// Token: 0x02000048 RID: 72
	internal class AspHelper
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x0000798C File Offset: 0x00005B8C
		private AspHelper()
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00007994 File Offset: 0x00005B94
		public static AspHelper.ISessionObject GetSessionObject()
		{
			AspHelper.ISessionObject result = null;
			AspHelper.IObjectContext objectContext;
			if (NativeMethods.CoGetObjectContext(ref AspHelper.IID_IObjectContext, out objectContext) == 0)
			{
				AspHelper.IGetContextProperties getContextProperties = (AspHelper.IGetContextProperties)objectContext;
				if (getContextProperties != null)
				{
					result = (AspHelper.ISessionObject)getContextProperties.GetProperty("Session");
					Marshal.ReleaseComObject(getContextProperties);
				}
				Marshal.ReleaseComObject(objectContext);
			}
			return result;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000079DC File Offset: 0x00005BDC
		public static AspHelper.IApplicationObject GetApplicationObject()
		{
			AspHelper.IApplicationObject result = null;
			AspHelper.IObjectContext objectContext;
			if (NativeMethods.CoGetObjectContext(ref AspHelper.IID_IObjectContext, out objectContext) == 0)
			{
				AspHelper.IGetContextProperties getContextProperties = (AspHelper.IGetContextProperties)objectContext;
				if (getContextProperties != null)
				{
					result = (AspHelper.IApplicationObject)getContextProperties.GetProperty("Application");
					Marshal.ReleaseComObject(getContextProperties);
				}
				Marshal.ReleaseComObject(objectContext);
			}
			return result;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007A24 File Offset: 0x00005C24
		public static AspHelper.IRequest GetRequestObject()
		{
			AspHelper.IRequest result = null;
			AspHelper.IObjectContext objectContext;
			if (NativeMethods.CoGetObjectContext(ref AspHelper.IID_IObjectContext, out objectContext) == 0)
			{
				AspHelper.IGetContextProperties getContextProperties = (AspHelper.IGetContextProperties)objectContext;
				if (getContextProperties != null)
				{
					result = (AspHelper.IRequest)getContextProperties.GetProperty("Request");
					Marshal.ReleaseComObject(getContextProperties);
				}
				Marshal.ReleaseComObject(objectContext);
			}
			return result;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007A6C File Offset: 0x00005C6C
		public static AspHelper.IResponse GetResponseObject()
		{
			AspHelper.IResponse result = null;
			AspHelper.IObjectContext objectContext;
			if (NativeMethods.CoGetObjectContext(ref AspHelper.IID_IObjectContext, out objectContext) == 0)
			{
				AspHelper.IGetContextProperties getContextProperties = (AspHelper.IGetContextProperties)objectContext;
				if (getContextProperties != null)
				{
					result = (AspHelper.IResponse)getContextProperties.GetProperty("Response");
					Marshal.ReleaseComObject(getContextProperties);
				}
				Marshal.ReleaseComObject(objectContext);
			}
			return result;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007AB3 File Offset: 0x00005CB3
		public static object GetComDefaultProperty(object o)
		{
			if (o == null)
			{
				return null;
			}
			return o.GetType().InvokeMember(string.Empty, BindingFlags.GetProperty, null, o, new object[0], CultureInfo.InvariantCulture);
		}

		// Token: 0x0400009E RID: 158
		private static Guid IID_IObjectContext = new Guid("51372ae0-cae7-11cf-be81-00aa00a2fa25");

		// Token: 0x02000049 RID: 73
		[Guid("51372ae0-cae7-11cf-be81-00aa00a2fa25")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IObjectContext
		{
		}

		// Token: 0x0200004A RID: 74
		[Guid("51372af4-cae7-11cf-be81-00aa00a2fa25")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IGetContextProperties
		{
			// Token: 0x060001EA RID: 490
			int Count();

			// Token: 0x060001EB RID: 491
			object GetProperty(string name);
		}

		// Token: 0x0200004B RID: 75
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("D97A6DA0-A865-11cf-83AF-00A0C90C2BD8")]
		[ComImport]
		public interface ISessionObject
		{
			// Token: 0x060001EC RID: 492
			string GetSessionID();

			// Token: 0x060001ED RID: 493
			object GetValue(string name);

			// Token: 0x060001EE RID: 494
			void PutValue(string name, object val);

			// Token: 0x060001EF RID: 495
			int GetTimeout();

			// Token: 0x060001F0 RID: 496
			void PutTimeout(int t);

			// Token: 0x060001F1 RID: 497
			void Abandon();

			// Token: 0x060001F2 RID: 498
			int GetCodePage();

			// Token: 0x060001F3 RID: 499
			void PutCodePage(int cp);

			// Token: 0x060001F4 RID: 500
			int GetLCID();

			// Token: 0x060001F5 RID: 501
			void PutLCID();
		}

		// Token: 0x0200004C RID: 76
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("D97A6DA0-A866-11cf-83AE-10A0C90C2BD8")]
		[ComImport]
		public interface IApplicationObject
		{
			// Token: 0x060001F6 RID: 502
			object GetValue(string name);

			// Token: 0x060001F7 RID: 503
			void PutValue(string name, object val);
		}

		// Token: 0x0200004D RID: 77
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("D97A6DA0-A85D-11cf-83AE-00A0C90C2BD8")]
		[ComImport]
		public interface IStringList
		{
			// Token: 0x060001F8 RID: 504
			object GetItem(object key);

			// Token: 0x060001F9 RID: 505
			int GetCount();

			// Token: 0x060001FA RID: 506
			object NewEnum();
		}

		// Token: 0x0200004E RID: 78
		[Guid("D97A6DA0-A85F-11df-83AE-00A0C90C2BD8")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		public interface IRequestDictionary
		{
			// Token: 0x060001FB RID: 507
			object GetItem(object var);

			// Token: 0x060001FC RID: 508
			object NewEnum();

			// Token: 0x060001FD RID: 509
			int GetCount();

			// Token: 0x060001FE RID: 510
			object Key(object varKey);
		}

		// Token: 0x0200004F RID: 79
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020400-0000-0000-C000-000000000046")]
		[ComImport]
		public interface IDispatch
		{
		}

		// Token: 0x02000050 RID: 80
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("D97A6DA0-A861-11cf-93AE-00A0C90C2BD8")]
		[ComImport]
		public interface IRequest
		{
			// Token: 0x060001FF RID: 511
			AspHelper.IDispatch GetItem(string name);

			// Token: 0x06000200 RID: 512
			AspHelper.IRequestDictionary GetQueryString();

			// Token: 0x06000201 RID: 513
			AspHelper.IRequestDictionary GetForm();

			// Token: 0x06000202 RID: 514
			AspHelper.IRequestDictionary GetBody();

			// Token: 0x06000203 RID: 515
			AspHelper.IRequestDictionary GetServerVariables();

			// Token: 0x06000204 RID: 516
			AspHelper.IRequestDictionary GetClientCertificates();

			// Token: 0x06000205 RID: 517
			AspHelper.IRequestDictionary GetCookies();

			// Token: 0x06000206 RID: 518
			int GetTotalBytes();

			// Token: 0x06000207 RID: 519
			void BinaryRead();
		}

		// Token: 0x02000051 RID: 81
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("D97A6DA0-A864-11cf-83BE-00A0C90C2BD8")]
		[ComImport]
		public interface IResponse
		{
			// Token: 0x06000208 RID: 520
			void GetBuffer();

			// Token: 0x06000209 RID: 521
			void PutBuffer();

			// Token: 0x0600020A RID: 522
			void GetContentType();

			// Token: 0x0600020B RID: 523
			void PutContentType();

			// Token: 0x0600020C RID: 524
			void GetExpires();

			// Token: 0x0600020D RID: 525
			void PutExpires();

			// Token: 0x0600020E RID: 526
			void GetExpiresAbsolute();

			// Token: 0x0600020F RID: 527
			void PutExpiresAbsolute();

			// Token: 0x06000210 RID: 528
			void GetCookies();

			// Token: 0x06000211 RID: 529
			void GetStatus();

			// Token: 0x06000212 RID: 530
			void PutStatus();

			// Token: 0x06000213 RID: 531
			void Add();

			// Token: 0x06000214 RID: 532
			void AddHeader();

			// Token: 0x06000215 RID: 533
			void AppendToLog();

			// Token: 0x06000216 RID: 534
			void BinaryWrite();

			// Token: 0x06000217 RID: 535
			void Clear();

			// Token: 0x06000218 RID: 536
			void End();

			// Token: 0x06000219 RID: 537
			void Flush();

			// Token: 0x0600021A RID: 538
			void Redirect();

			// Token: 0x0600021B RID: 539
			void Write(object text);
		}

		// Token: 0x02000052 RID: 82
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[Guid("71EAF260-0CE0-11D0-A53E-00A0C90C2091")]
		[ComImport]
		public interface IReadCookie
		{
			// Token: 0x0600021C RID: 540
			void GetItem(object key, out object val);

			// Token: 0x0600021D RID: 541
			object HasKeys();

			// Token: 0x0600021E RID: 542
			void GetNewEnum();

			// Token: 0x0600021F RID: 543
			void GetCount(out int count);

			// Token: 0x06000220 RID: 544
			object GetKey(object key);
		}
	}
}
