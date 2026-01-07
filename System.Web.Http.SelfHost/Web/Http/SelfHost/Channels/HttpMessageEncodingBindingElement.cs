using System;
using System.ServiceModel.Channels;
using System.Web.Http.SelfHost.Properties;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x02000014 RID: 20
	internal sealed class HttpMessageEncodingBindingElement : MessageEncodingBindingElement
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000492C File Offset: 0x00002B2C
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00004934 File Offset: 0x00002B34
		public override MessageVersion MessageVersion
		{
			get
			{
				return MessageVersion.None;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("value");
				}
				if (value != MessageVersion.None)
				{
					throw Error.NotSupported(SRResources.OnlyMessageVersionNoneSupportedOnHttpMessageEncodingBindingElement, new object[]
					{
						typeof(HttpMessageEncodingBindingElement).Name
					});
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000497C File Offset: 0x00002B7C
		public override bool CanBuildChannelFactory<TChannel>(BindingContext context)
		{
			return false;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004980 File Offset: 0x00002B80
		public override IChannelFactory<TChannel> BuildChannelFactory<TChannel>(BindingContext context)
		{
			throw Error.NotSupported(SRResources.ChannelFactoryNotSupported, new object[]
			{
				typeof(HttpMessageEncodingBindingElement).Name,
				typeof(IChannelFactory).Name
			});
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000049C3 File Offset: 0x00002BC3
		public override bool CanBuildChannelListener<TChannel>(BindingContext context)
		{
			if (context == null)
			{
				throw Error.ArgumentNull("context");
			}
			context.BindingParameters.Add(this);
			return HttpMessageEncodingBindingElement.IsChannelShapeSupported<TChannel>() && context.CanBuildInnerChannelListener<TChannel>();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000049F0 File Offset: 0x00002BF0
		public override IChannelListener<TChannel> BuildChannelListener<TChannel>(BindingContext context)
		{
			if (context == null)
			{
				throw Error.ArgumentNull("context");
			}
			if (!HttpMessageEncodingBindingElement.IsChannelShapeSupported<TChannel>())
			{
				throw Error.NotSupported(SRResources.ChannelShapeNotSupported, new object[]
				{
					typeof(HttpMessageEncodingBindingElement).Name,
					typeof(IReplyChannel).Name
				});
			}
			context.BindingParameters.Add(this);
			IChannelListener<IReplyChannel> channelListener = context.BuildInnerChannelListener<IReplyChannel>();
			if (channelListener == null)
			{
				return null;
			}
			return (IChannelListener<TChannel>)new HttpMessageEncodingChannelListener(context.Binding, channelListener);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004A72 File Offset: 0x00002C72
		public override BindingElement Clone()
		{
			return new HttpMessageEncodingBindingElement();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004A79 File Offset: 0x00002C79
		public override MessageEncoderFactory CreateMessageEncoderFactory()
		{
			return new HttpMessageEncoderFactory();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004A80 File Offset: 0x00002C80
		private static bool IsChannelShapeSupported<TChannel>()
		{
			return typeof(TChannel) == HttpMessageEncodingBindingElement._replyChannelType;
		}

		// Token: 0x04000019 RID: 25
		private static readonly Type _replyChannelType = typeof(IReplyChannel);
	}
}
