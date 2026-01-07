using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using NLog.Common;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Calls the specified web service on each log message.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/WebService_target">Documentation on NLog Wiki</seealso>
	/// <remarks>
	/// The web service must implement a method that accepts a number of string parameters.
	/// </remarks>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/WebService/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/WebService/Simple/Example.cs" />
	/// <p>The example web service that works with this example is shown below</p>
	/// <code lang="C#" source="examples/targets/Configuration API/WebService/Simple/WebService1/Service1.asmx.cs" />
	/// </example>
	// Token: 0x02000125 RID: 293
	[Target("WebService")]
	public sealed class WebServiceTarget : MethodCallTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.WebServiceTarget" /> class.
		/// </summary>
		// Token: 0x0600099B RID: 2459 RVA: 0x0001A1D1 File Offset: 0x000183D1
		public WebServiceTarget()
		{
			this.Protocol = WebServiceProtocol.Soap11;
			this.Encoding = Encoding.UTF8;
		}

		/// <summary>
		/// Gets or sets the web service URL.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0001A1EB File Offset: 0x000183EB
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0001A1F3 File Offset: 0x000183F3
		public Uri Url { get; set; }

		/// <summary>
		/// Gets or sets the Web service method name.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0001A1FC File Offset: 0x000183FC
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0001A204 File Offset: 0x00018404
		public string MethodName { get; set; }

		/// <summary>
		/// Gets or sets the Web service namespace.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0001A20D File Offset: 0x0001840D
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0001A215 File Offset: 0x00018415
		public string Namespace { get; set; }

		/// <summary>
		/// Gets or sets the protocol to be used when calling web service.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0001A21E File Offset: 0x0001841E
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0001A226 File Offset: 0x00018426
		[DefaultValue("Soap11")]
		public WebServiceProtocol Protocol { get; set; }

		/// <summary>
		/// Gets or sets the encoding.
		/// </summary>
		/// <docgen category="Web Service Options" order="10" />
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0001A22F File Offset: 0x0001842F
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0001A237 File Offset: 0x00018437
		public Encoding Encoding { get; set; }

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		// Token: 0x060009A6 RID: 2470 RVA: 0x0001A240 File Offset: 0x00018440
		protected override void DoInvoke(object[] parameters)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Invokes the web service method.
		/// </summary>
		/// <param name="parameters">Parameters to be passed.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060009A7 RID: 2471 RVA: 0x0001A368 File Offset: 0x00018568
		protected override void DoInvoke(object[] parameters, AsyncContinuation continuation)
		{
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(this.Url);
			byte[] postPayload = null;
			switch (this.Protocol)
			{
			case WebServiceProtocol.Soap11:
				postPayload = this.PrepareSoap11Request(request, parameters);
				break;
			case WebServiceProtocol.Soap12:
				postPayload = this.PrepareSoap12Request(request, parameters);
				break;
			case WebServiceProtocol.HttpPost:
				postPayload = this.PreparePostRequest(request, parameters);
				break;
			case WebServiceProtocol.HttpGet:
				throw new NotSupportedException();
			}
			AsyncContinuation sendContinuation = delegate(Exception ex)
			{
				if (ex != null)
				{
					continuation(ex);
					return;
				}
				request.BeginGetResponse(delegate(IAsyncResult r)
				{
					try
					{
						using (request.EndGetResponse(r))
						{
						}
						continuation(null);
					}
					catch (Exception exception)
					{
						if (exception.MustBeRethrown())
						{
							throw;
						}
						continuation(exception);
					}
				}, null);
			};
			if (postPayload != null && postPayload.Length > 0)
			{
				request.BeginGetRequestStream(delegate(IAsyncResult r)
				{
					try
					{
						using (Stream stream = request.EndGetRequestStream(r))
						{
							stream.Write(postPayload, 0, postPayload.Length);
						}
						sendContinuation(null);
					}
					catch (Exception exception)
					{
						if (exception.MustBeRethrown())
						{
							throw;
						}
						continuation(exception);
					}
				}, null);
				return;
			}
			sendContinuation(null);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0001A454 File Offset: 0x00018654
		private byte[] PrepareSoap11Request(HttpWebRequest request, object[] parameters)
		{
			request.Method = "POST";
			request.ContentType = "text/xml; charset=" + this.Encoding.WebName;
			if (this.Namespace.EndsWith("/", StringComparison.Ordinal))
			{
				request.Headers["SOAPAction"] = this.Namespace + this.MethodName;
			}
			else
			{
				request.Headers["SOAPAction"] = this.Namespace + "/" + this.MethodName;
			}
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
				{
					Encoding = this.Encoding
				});
				xmlWriter.WriteStartElement("soap", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				xmlWriter.WriteStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
				xmlWriter.WriteStartElement(this.MethodName, this.Namespace);
				int num = 0;
				foreach (MethodCallParameter methodCallParameter in base.Parameters)
				{
					xmlWriter.WriteElementString(methodCallParameter.Name, Convert.ToString(parameters[num], CultureInfo.InvariantCulture));
					num++;
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0001A5D4 File Offset: 0x000187D4
		private byte[] PrepareSoap12Request(HttpWebRequest request, object[] parameterValues)
		{
			request.Method = "POST";
			request.ContentType = "text/xml; charset=" + this.Encoding.WebName;
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
				{
					Encoding = this.Encoding
				});
				xmlWriter.WriteStartElement("soap12", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
				xmlWriter.WriteStartElement("Body", "http://www.w3.org/2003/05/soap-envelope");
				xmlWriter.WriteStartElement(this.MethodName, this.Namespace);
				int num = 0;
				foreach (MethodCallParameter methodCallParameter in base.Parameters)
				{
					xmlWriter.WriteElementString(methodCallParameter.Name, Convert.ToString(parameterValues[num], CultureInfo.InvariantCulture));
					num++;
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0001A6F8 File Offset: 0x000188F8
		private byte[] PreparePostRequest(HttpWebRequest request, object[] parameterValues)
		{
			request.Method = "POST";
			request.ContentType = "application/x-www-form-urlencoded; charset=" + this.Encoding.WebName;
			string value = string.Empty;
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream, this.Encoding);
				streamWriter.Write(string.Empty);
				int num = 0;
				foreach (MethodCallParameter methodCallParameter in base.Parameters)
				{
					streamWriter.Write(value);
					streamWriter.Write(methodCallParameter.Name);
					streamWriter.Write("=");
					streamWriter.Write(UrlHelper.UrlEncode(Convert.ToString(parameterValues[num], CultureInfo.InvariantCulture), true));
					value = "&";
					num++;
				}
				streamWriter.Flush();
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0400030E RID: 782
		private const string SoapEnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

		// Token: 0x0400030F RID: 783
		private const string Soap12EnvelopeNamespace = "http://www.w3.org/2003/05/soap-envelope";
	}
}
