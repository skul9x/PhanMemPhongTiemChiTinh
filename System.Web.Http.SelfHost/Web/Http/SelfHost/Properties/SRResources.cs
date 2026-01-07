using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.Http.SelfHost.Properties
{
	// Token: 0x0200000F RID: 15
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class SRResources
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00003DE5 File Offset: 0x00001FE5
		internal SRResources()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003DF0 File Offset: 0x00001FF0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(SRResources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Web.Http.SelfHost.Properties.SRResources", typeof(SRResources).Assembly);
					SRResources.resourceMan = resourceManager;
				}
				return SRResources.resourceMan;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E2F File Offset: 0x0000202F
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003E36 File Offset: 0x00002036
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return SRResources.resourceCulture;
			}
			set
			{
				SRResources.resourceCulture = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003E3E File Offset: 0x0000203E
		internal static string AsyncResultAlreadyEnded
		{
			get
			{
				return SRResources.ResourceManager.GetString("AsyncResultAlreadyEnded", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003E54 File Offset: 0x00002054
		internal static string AsyncResultCompletedTwice
		{
			get
			{
				return SRResources.ResourceManager.GetString("AsyncResultCompletedTwice", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003E6A File Offset: 0x0000206A
		internal static string BufferedOutputStreamQuotaExceeded
		{
			get
			{
				return SRResources.ResourceManager.GetString("BufferedOutputStreamQuotaExceeded", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003E80 File Offset: 0x00002080
		internal static string CannotUseOtherClientCredentialTypeWithX509CertificateValidator
		{
			get
			{
				return SRResources.ResourceManager.GetString("CannotUseOtherClientCredentialTypeWithX509CertificateValidator", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003E96 File Offset: 0x00002096
		internal static string CannotUseOtherClientCredentialTypeWithUserNamePasswordValidator
		{
			get
			{
				return SRResources.ResourceManager.GetString("CannotUseOtherClientCredentialTypeWithUserNamePasswordValidator", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003EAC File Offset: 0x000020AC
		internal static string CertificateUnsupportedForHttpTransportCredentialOnly
		{
			get
			{
				return SRResources.ResourceManager.GetString("CertificateUnsupportedForHttpTransportCredentialOnly", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003EC2 File Offset: 0x000020C2
		internal static string ChannelFactoryNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("ChannelFactoryNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003ED8 File Offset: 0x000020D8
		internal static string ChannelShapeNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("ChannelShapeNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003EEE File Offset: 0x000020EE
		internal static string EncoderMessageVersionMismatch
		{
			get
			{
				return SRResources.ResourceManager.GetString("EncoderMessageVersionMismatch", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003F04 File Offset: 0x00002104
		internal static string HttpMessageEncoderFactoryDoesNotSupportSessionEncoder
		{
			get
			{
				return SRResources.ResourceManager.GetString("HttpMessageEncoderFactoryDoesNotSupportSessionEncoder", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003F1A File Offset: 0x0000211A
		internal static string HttpMessageHandlerInvalidMessage
		{
			get
			{
				return SRResources.ResourceManager.GetString("HttpMessageHandlerInvalidMessage", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003F30 File Offset: 0x00002130
		internal static string HttpServerAlreadyRunning
		{
			get
			{
				return SRResources.ResourceManager.GetString("HttpServerAlreadyRunning", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003F46 File Offset: 0x00002146
		internal static string InnerListenerFactoryNotSet
		{
			get
			{
				return SRResources.ResourceManager.GetString("InnerListenerFactoryNotSet", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003F5C File Offset: 0x0000215C
		internal static string InvalidAsyncResult
		{
			get
			{
				return SRResources.ResourceManager.GetString("InvalidAsyncResult", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003F72 File Offset: 0x00002172
		internal static string InvalidAsyncResultImplementation
		{
			get
			{
				return SRResources.ResourceManager.GetString("InvalidAsyncResultImplementation", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003F88 File Offset: 0x00002188
		internal static string InvalidAsyncResultImplementationGeneric
		{
			get
			{
				return SRResources.ResourceManager.GetString("InvalidAsyncResultImplementationGeneric", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003F9E File Offset: 0x0000219E
		internal static string InvalidChannelListener
		{
			get
			{
				return SRResources.ResourceManager.GetString("InvalidChannelListener", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003FB4 File Offset: 0x000021B4
		internal static string InvalidNullAsyncResult
		{
			get
			{
				return SRResources.ResourceManager.GetString("InvalidNullAsyncResult", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003FCA File Offset: 0x000021CA
		internal static string MessageBodyIsHttpRequestMessageWithKnownContentLength
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageBodyIsHttpRequestMessageWithKnownContentLength", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003FE0 File Offset: 0x000021E0
		internal static string MessageBodyIsHttpRequestMessageWithUnknownContentLength
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageBodyIsHttpRequestMessageWithUnknownContentLength", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003FF6 File Offset: 0x000021F6
		internal static string MessageBodyIsHttpResponseMessageWithKnownContentLength
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageBodyIsHttpResponseMessageWithKnownContentLength", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000400C File Offset: 0x0000220C
		internal static string MessageBodyIsHttpResponseMessageWithUnknownContentLength
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageBodyIsHttpResponseMessageWithUnknownContentLength", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004022 File Offset: 0x00002222
		internal static string MessageClosed
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageClosed", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004038 File Offset: 0x00002238
		internal static string MessageInvalidForHttpMessageEncoder
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageInvalidForHttpMessageEncoder", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000404E File Offset: 0x0000224E
		internal static string MessageReadWriteCopyNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("MessageReadWriteCopyNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00004064 File Offset: 0x00002264
		internal static string NonHttpMessageMustBeEmpty
		{
			get
			{
				return SRResources.ResourceManager.GetString("NonHttpMessageMustBeEmpty", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000407A File Offset: 0x0000227A
		internal static string NonnegativeNumberRequired
		{
			get
			{
				return SRResources.ResourceManager.GetString("NonnegativeNumberRequired", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004090 File Offset: 0x00002290
		internal static string OnlyMessageVersionNoneSupportedOnHttpMessageEncodingBindingElement
		{
			get
			{
				return SRResources.ResourceManager.GetString("OnlyMessageVersionNoneSupportedOnHttpMessageEncodingBindingElement", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000040A6 File Offset: 0x000022A6
		internal static string ParameterMustBeLessThanOrEqualSecondParameter
		{
			get
			{
				return SRResources.ResourceManager.GetString("ParameterMustBeLessThanOrEqualSecondParameter", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000040BC File Offset: 0x000022BC
		internal static string ReadNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("ReadNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000040D2 File Offset: 0x000022D2
		internal static string RequestCancelled
		{
			get
			{
				return SRResources.ResourceManager.GetString("RequestCancelled", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000040E8 File Offset: 0x000022E8
		internal static string RequestMissingHttpRequestMessageProperty
		{
			get
			{
				return SRResources.ResourceManager.GetString("RequestMissingHttpRequestMessageProperty", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000040FE File Offset: 0x000022FE
		internal static string RequestMissingToHeader
		{
			get
			{
				return SRResources.ResourceManager.GetString("RequestMissingToHeader", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004114 File Offset: 0x00002314
		internal static string SeekNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("SeekNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000412A File Offset: 0x0000232A
		internal static string ValueMustBeNonNegative
		{
			get
			{
				return SRResources.ResourceManager.GetString("ValueMustBeNonNegative", SRResources.resourceCulture);
			}
		}

		// Token: 0x0400000B RID: 11
		private static ResourceManager resourceMan;

		// Token: 0x0400000C RID: 12
		private static CultureInfo resourceCulture;
	}
}
