INSERT INTO OutboxMessages (Id, AggregateType, AggregateId, Type, Payload, OccurredAtUtc, Version, RetryCount)
SELECT 
    NEWID(), 
    'Order', 
    o.Id, 
    'OrderCreated',
    '{"OrderId":"' + CAST(o.Id AS NVARCHAR(36)) + '","CustomerId":"' + CAST(o.CustomerId AS NVARCHAR(36)) + '","CurrencyCode":"' + o.CurrencyCode + '","TotalAmount":' + CAST(o.TotalAmount AS NVARCHAR(20)) + ',"CreatedAtUtc":"' + CONVERT(NVARCHAR(30), o.CreatedAt, 127) + '","CorrelationId":"' + CAST(NEWID() AS NVARCHAR(36)) + '","LineItems":[{"ProductSku":"' + li.ProductSku + '","Quantity":' + CAST(li.Quantity AS NVARCHAR(10)) + ',"UnitPrice":' + CAST(li.UnitPrice AS NVARCHAR(20)) + '}]}',
    GETUTCDATE(), 
    1, 
    0 
FROM Orders o 
INNER JOIN OrderLineItems li ON o.Id = li.OrderId 
WHERE o.Status = 0 
AND NOT EXISTS (SELECT 1 FROM OutboxMessages om WHERE om.AggregateId = o.Id)
