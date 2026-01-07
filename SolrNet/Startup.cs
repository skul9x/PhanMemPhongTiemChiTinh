using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Practices.ServiceLocation;
using SolrNet.Impl;
using SolrNet.Impl.DocumentPropertyVisitors;
using SolrNet.Impl.FacetQuerySerializers;
using SolrNet.Impl.FieldParsers;
using SolrNet.Impl.FieldSerializers;
using SolrNet.Impl.QuerySerializers;
using SolrNet.Impl.ResponseParsers;
using SolrNet.Mapping;
using SolrNet.Mapping.Validation;
using SolrNet.Mapping.Validation.Rules;
using SolrNet.Schema;
using SolrNet.Utils;

namespace SolrNet
{
	// Token: 0x02000141 RID: 321
	public static class Startup
	{
		// Token: 0x060006F3 RID: 1779 RVA: 0x0001DA39 File Offset: 0x0001BC39
		static Startup()
		{
			Startup.InitContainer();
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001DC1C File Offset: 0x0001BE1C
		public static void InitContainer()
		{
			ServiceLocator.SetLocatorProvider(() => Startup.Container);
			Startup.Container.Clear();
			MemoizingMappingManager mapper = new MemoizingMappingManager(new AttributesMappingManager());
			Startup.Container.Register<IReadOnlyMappingManager>((IContainer c) => mapper);
			DefaultFieldParser fieldParser = new DefaultFieldParser();
			Startup.Container.Register<ISolrFieldParser>((IContainer c) => fieldParser);
			DefaultFieldSerializer fieldSerializer = new DefaultFieldSerializer();
			Startup.Container.Register<ISolrFieldSerializer>((IContainer c) => fieldSerializer);
			Startup.Container.Register<ISolrQuerySerializer>((IContainer c) => new DefaultQuerySerializer(c.GetInstance<ISolrFieldSerializer>()));
			Startup.Container.Register<ISolrFacetQuerySerializer>((IContainer c) => new DefaultFacetQuerySerializer(c.GetInstance<ISolrQuerySerializer>(), c.GetInstance<ISolrFieldSerializer>()));
			Startup.Container.Register<ISolrDocumentPropertyVisitor>((IContainer c) => new DefaultDocumentVisitor(c.GetInstance<IReadOnlyMappingManager>(), c.GetInstance<ISolrFieldParser>()));
			SolrSchemaParser solrSchemaParser = new SolrSchemaParser();
			Startup.Container.Register<ISolrSchemaParser>((IContainer c) => solrSchemaParser);
			SolrDIHStatusParser solrDIHStatusParser = new SolrDIHStatusParser();
			Startup.Container.Register<ISolrDIHStatusParser>((IContainer c) => solrDIHStatusParser);
			HeaderResponseParser<string> headerParser = new HeaderResponseParser<string>();
			Startup.Container.Register<ISolrHeaderResponseParser>((IContainer c) => headerParser);
			ExtractResponseParser extractResponseParser = new ExtractResponseParser(headerParser);
			Startup.Container.Register<ISolrExtractResponseParser>((IContainer c) => extractResponseParser);
			Startup.Container.Register<IValidationRule>(typeof(MappedPropertiesIsInSolrSchemaRule).FullName, (IContainer c) => new MappedPropertiesIsInSolrSchemaRule());
			Startup.Container.Register<IValidationRule>(typeof(RequiredFieldsAreMappedRule).FullName, (IContainer c) => new RequiredFieldsAreMappedRule());
			Startup.Container.Register<IValidationRule>(typeof(UniqueKeyMatchesMappingRule).FullName, (IContainer c) => new UniqueKeyMatchesMappingRule());
			Startup.Container.Register<IValidationRule>(typeof(MultivaluedMappedToCollectionRule).FullName, (IContainer c) => new MultivaluedMappedToCollectionRule());
			Startup.Container.Register<IMappingValidator>((IContainer c) => new MappingValidator(c.GetInstance<IReadOnlyMappingManager>(), c.GetAllInstances<IValidationRule>().ToArray<IValidationRule>()));
			Startup.Container.Register<ISolrStatusResponseParser>((IContainer c) => new SolrStatusResponseParser());
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001DF10 File Offset: 0x0001C110
		public static void Init<T>(string serverURL)
		{
			SolrConnection connection = new SolrConnection(serverURL);
			Startup.Init<T>(connection);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
		public static void Init<T>(ISolrConnection connection)
		{
			string text = string.Format("{0}.{1}.{2}", typeof(SolrConnection), typeof(T), connection.GetType());
			Startup.Container.Register<ISolrConnection>(text, (IContainer c) => connection);
			SolrDocumentActivator<T> activator = new SolrDocumentActivator<T>();
			Startup.Container.Register<ISolrDocumentActivator<T>>((IContainer c) => activator);
			Startup.Container.Register<ISolrDocumentResponseParser<T>>(new Converter<IContainer, ISolrDocumentResponseParser<T>>(Startup.ChooseDocumentResponseParser<T>));
			Startup.Container.Register<ISolrAbstractResponseParser<T>>((IContainer c) => new DefaultResponseParser<T>(c.GetInstance<ISolrDocumentResponseParser<T>>()));
			Startup.Container.Register<ISolrMoreLikeThisHandlerQueryResultsParser<T>>((IContainer c) => new SolrMoreLikeThisHandlerQueryResultsParser<T>(c.GetAllInstances<ISolrAbstractResponseParser<T>>().ToArray<ISolrAbstractResponseParser<T>>()));
			Startup.Container.Register<ISolrQueryExecuter<T>>((IContainer c) => new SolrQueryExecuter<T>(c.GetInstance<ISolrAbstractResponseParser<T>>(), connection, c.GetInstance<ISolrQuerySerializer>(), c.GetInstance<ISolrFacetQuerySerializer>(), c.GetInstance<ISolrMoreLikeThisHandlerQueryResultsParser<T>>()));
			Startup.Container.Register<ISolrDocumentSerializer<T>>(new Converter<IContainer, ISolrDocumentSerializer<T>>(Startup.ChooseDocumentSerializer<T>));
			Startup.Container.Register<ISolrBasicOperations<T>>((IContainer c) => new SolrBasicServer<T>(connection, c.GetInstance<ISolrQueryExecuter<T>>(), c.GetInstance<ISolrDocumentSerializer<T>>(), c.GetInstance<ISolrSchemaParser>(), c.GetInstance<ISolrHeaderResponseParser>(), c.GetInstance<ISolrQuerySerializer>(), c.GetInstance<ISolrDIHStatusParser>(), c.GetInstance<ISolrExtractResponseParser>()));
			Startup.Container.Register<ISolrBasicReadOnlyOperations<T>>((IContainer c) => new SolrBasicServer<T>(connection, c.GetInstance<ISolrQueryExecuter<T>>(), c.GetInstance<ISolrDocumentSerializer<T>>(), c.GetInstance<ISolrSchemaParser>(), c.GetInstance<ISolrHeaderResponseParser>(), c.GetInstance<ISolrQuerySerializer>(), c.GetInstance<ISolrDIHStatusParser>(), c.GetInstance<ISolrExtractResponseParser>()));
			Startup.Container.Register<ISolrOperations<T>>((IContainer c) => new SolrServer<T>(c.GetInstance<ISolrBasicOperations<T>>(), Startup.Container.GetInstance<IReadOnlyMappingManager>(), Startup.Container.GetInstance<IMappingValidator>()));
			Startup.Container.Register<ISolrReadOnlyOperations<T>>((IContainer c) => new SolrServer<T>(c.GetInstance<ISolrBasicOperations<T>>(), Startup.Container.GetInstance<IReadOnlyMappingManager>(), Startup.Container.GetInstance<IMappingValidator>()));
			string key = typeof(ISolrCoreAdmin).Name + text;
			Startup.Container.Register<ISolrCoreAdmin>(key, (IContainer c) => new SolrCoreAdmin(connection, c.GetInstance<ISolrHeaderResponseParser>(), c.GetInstance<ISolrStatusResponseParser>()));
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001E270 File Offset: 0x0001C470
		private static ISolrDocumentSerializer<T> ChooseDocumentSerializer<T>(IServiceLocator c)
		{
			ISolrDocumentSerializer<T> result;
			if (typeof(T) == typeof(Dictionary<string, object>))
			{
				result = (ISolrDocumentSerializer<T>)new SolrDictionarySerializer(c.GetInstance<ISolrFieldSerializer>());
			}
			else
			{
				result = new SolrDocumentSerializer<T>(c.GetInstance<IReadOnlyMappingManager>(), c.GetInstance<ISolrFieldSerializer>());
			}
			return result;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001E2C8 File Offset: 0x0001C4C8
		private static ISolrDocumentResponseParser<T> ChooseDocumentResponseParser<T>(IServiceLocator c)
		{
			ISolrDocumentResponseParser<T> result;
			if (typeof(T) == typeof(Dictionary<string, object>))
			{
				result = (ISolrDocumentResponseParser<T>)new SolrDictionaryDocumentResponseParser(c.GetInstance<ISolrFieldParser>());
			}
			else
			{
				result = new SolrDocumentResponseParser<T>(c.GetInstance<IReadOnlyMappingManager>(), c.GetInstance<ISolrDocumentPropertyVisitor>(), c.GetInstance<ISolrDocumentActivator<T>>());
			}
			return result;
		}

		// Token: 0x04000289 RID: 649
		public static readonly Container Container = new Container();
	}
}
