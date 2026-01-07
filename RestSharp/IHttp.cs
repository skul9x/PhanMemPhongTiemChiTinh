using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace RestSharp
{
	// Token: 0x02000032 RID: 50
	public interface IHttp
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001B3 RID: 435
		// (set) Token: 0x060001B4 RID: 436
		Action<Stream> ResponseWriter { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001B5 RID: 437
		// (set) Token: 0x060001B6 RID: 438
		CookieContainer CookieContainer { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001B7 RID: 439
		// (set) Token: 0x060001B8 RID: 440
		ICredentials Credentials { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001B9 RID: 441
		// (set) Token: 0x060001BA RID: 442
		bool AlwaysMultipartFormData { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001BB RID: 443
		// (set) Token: 0x060001BC RID: 444
		string UserAgent { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BD RID: 445
		// (set) Token: 0x060001BE RID: 446
		int Timeout { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BF RID: 447
		// (set) Token: 0x060001C0 RID: 448
		int ReadWriteTimeout { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001C1 RID: 449
		// (set) Token: 0x060001C2 RID: 450
		bool FollowRedirects { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001C3 RID: 451
		// (set) Token: 0x060001C4 RID: 452
		X509CertificateCollection ClientCertificates { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C5 RID: 453
		// (set) Token: 0x060001C6 RID: 454
		int? MaxRedirects { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C7 RID: 455
		// (set) Token: 0x060001C8 RID: 456
		bool UseDefaultCredentials { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001C9 RID: 457
		// (set) Token: 0x060001CA RID: 458
		Encoding Encoding { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001CB RID: 459
		IList<HttpHeader> Headers { get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001CC RID: 460
		IList<HttpParameter> Parameters { get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001CD RID: 461
		IList<HttpFile> Files { get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CE RID: 462
		IList<HttpCookie> Cookies { get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001CF RID: 463
		// (set) Token: 0x060001D0 RID: 464
		string RequestBody { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D1 RID: 465
		// (set) Token: 0x060001D2 RID: 466
		string RequestContentType { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D3 RID: 467
		// (set) Token: 0x060001D4 RID: 468
		bool PreAuthenticate { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D5 RID: 469
		// (set) Token: 0x060001D6 RID: 470
		RequestCachePolicy CachePolicy { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D7 RID: 471
		// (set) Token: 0x060001D8 RID: 472
		byte[] RequestBodyBytes { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D9 RID: 473
		// (set) Token: 0x060001DA RID: 474
		Uri Url { get; set; }

		// Token: 0x060001DB RID: 475
		HttpWebRequest DeleteAsync(Action<HttpResponse> action);

		// Token: 0x060001DC RID: 476
		HttpWebRequest GetAsync(Action<HttpResponse> action);

		// Token: 0x060001DD RID: 477
		HttpWebRequest HeadAsync(Action<HttpResponse> action);

		// Token: 0x060001DE RID: 478
		HttpWebRequest OptionsAsync(Action<HttpResponse> action);

		// Token: 0x060001DF RID: 479
		HttpWebRequest PostAsync(Action<HttpResponse> action);

		// Token: 0x060001E0 RID: 480
		HttpWebRequest PutAsync(Action<HttpResponse> action);

		// Token: 0x060001E1 RID: 481
		HttpWebRequest PatchAsync(Action<HttpResponse> action);

		// Token: 0x060001E2 RID: 482
		HttpWebRequest MergeAsync(Action<HttpResponse> action);

		// Token: 0x060001E3 RID: 483
		HttpWebRequest AsPostAsync(Action<HttpResponse> action, string httpMethod);

		// Token: 0x060001E4 RID: 484
		HttpWebRequest AsGetAsync(Action<HttpResponse> action, string httpMethod);

		// Token: 0x060001E5 RID: 485
		HttpResponse Delete();

		// Token: 0x060001E6 RID: 486
		HttpResponse Get();

		// Token: 0x060001E7 RID: 487
		HttpResponse Head();

		// Token: 0x060001E8 RID: 488
		HttpResponse Options();

		// Token: 0x060001E9 RID: 489
		HttpResponse Post();

		// Token: 0x060001EA RID: 490
		HttpResponse Put();

		// Token: 0x060001EB RID: 491
		HttpResponse Patch();

		// Token: 0x060001EC RID: 492
		HttpResponse Merge();

		// Token: 0x060001ED RID: 493
		HttpResponse AsPost(string httpMethod);

		// Token: 0x060001EE RID: 494
		HttpResponse AsGet(string httpMethod);

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001EF RID: 495
		// (set) Token: 0x060001F0 RID: 496
		IWebProxy Proxy { get; set; }
	}
}
