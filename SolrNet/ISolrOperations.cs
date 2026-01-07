using System;
using System.Collections.Generic;
using SolrNet.Mapping.Validation;

namespace SolrNet
{
	// Token: 0x02000105 RID: 261
	public interface ISolrOperations<T> : ISolrReadOnlyOperations<T>, ISolrBasicReadOnlyOperations<T>
	{
		// Token: 0x06000565 RID: 1381
		ResponseHeader Commit();

		// Token: 0x06000566 RID: 1382
		ResponseHeader Rollback();

		// Token: 0x06000567 RID: 1383
		ResponseHeader Optimize();

		// Token: 0x06000568 RID: 1384
		ResponseHeader Add(T doc);

		// Token: 0x06000569 RID: 1385
		ResponseHeader Add(T doc, AddParameters parameters);

		// Token: 0x0600056A RID: 1386
		ResponseHeader AddWithBoost(T doc, double boost);

		// Token: 0x0600056B RID: 1387
		ResponseHeader AddWithBoost(T doc, double boost, AddParameters parameters);

		// Token: 0x0600056C RID: 1388
		ExtractResponse Extract(ExtractParameters parameters);

		// Token: 0x0600056D RID: 1389
		[Obsolete("Use AddRange instead")]
		ResponseHeader Add(IEnumerable<T> docs);

		// Token: 0x0600056E RID: 1390
		ResponseHeader AddRange(IEnumerable<T> docs);

		// Token: 0x0600056F RID: 1391
		[Obsolete("Use AddRange instead")]
		ResponseHeader Add(IEnumerable<T> docs, AddParameters parameters);

		// Token: 0x06000570 RID: 1392
		ResponseHeader AddRange(IEnumerable<T> docs, AddParameters parameters);

		// Token: 0x06000571 RID: 1393
		[Obsolete("Use AddRangeWithBoost instead")]
		ResponseHeader AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs);

		// Token: 0x06000572 RID: 1394
		ResponseHeader AddRangeWithBoost(IEnumerable<KeyValuePair<T, double?>> docs);

		// Token: 0x06000573 RID: 1395
		[Obsolete("Use AddRangeWithBoost instead")]
		ResponseHeader AddWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters);

		// Token: 0x06000574 RID: 1396
		ResponseHeader AddRangeWithBoost(IEnumerable<KeyValuePair<T, double?>> docs, AddParameters parameters);

		// Token: 0x06000575 RID: 1397
		ResponseHeader Delete(T doc);

		// Token: 0x06000576 RID: 1398
		ResponseHeader Delete(T doc, DeleteParameters parameters);

		// Token: 0x06000577 RID: 1399
		ResponseHeader Delete(IEnumerable<T> docs);

		// Token: 0x06000578 RID: 1400
		ResponseHeader Delete(IEnumerable<T> docs, DeleteParameters parameters);

		// Token: 0x06000579 RID: 1401
		ResponseHeader Delete(ISolrQuery q);

		// Token: 0x0600057A RID: 1402
		ResponseHeader Delete(ISolrQuery q, DeleteParameters parameters);

		// Token: 0x0600057B RID: 1403
		ResponseHeader Delete(string id);

		// Token: 0x0600057C RID: 1404
		ResponseHeader Delete(string id, DeleteParameters parameters);

		// Token: 0x0600057D RID: 1405
		ResponseHeader Delete(IEnumerable<string> ids);

		// Token: 0x0600057E RID: 1406
		ResponseHeader Delete(IEnumerable<string> ids, DeleteParameters parameters);

		// Token: 0x0600057F RID: 1407
		ResponseHeader Delete(IEnumerable<string> ids, ISolrQuery q);

		// Token: 0x06000580 RID: 1408
		ResponseHeader Delete(IEnumerable<string> ids, ISolrQuery q, DeleteParameters parameters);

		// Token: 0x06000581 RID: 1409
		ResponseHeader BuildSpellCheckDictionary();

		// Token: 0x06000582 RID: 1410
		IEnumerable<ValidationResult> EnumerateValidationResults();
	}
}
