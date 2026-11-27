IF OBJECT_ID('dbo.m_sales_invoice','U') IS NULL BEGIN
CREATE TABLE dbo.m_sales_invoice (id INT IDENTITY PRIMARY KEY, invoice_no NVARCHAR(100) NOT NULL, customer_id INT NULL, invoice_date DATETIME2 NOT NULL, total_amount DECIMAL(18,2) NOT NULL,
CONSTRAINT FK_sales_invoice_customer FOREIGN KEY(customer_id) REFERENCES dbo.m_customer(id));
CREATE TABLE dbo.m_sales_invoice_item (id INT IDENTITY PRIMARY KEY, sales_invoice_id INT NOT NULL, inspection_form_id INT NOT NULL, mtr DECIMAL(18,2) NOT NULL, rate DECIMAL(18,2) NOT NULL, amount DECIMAL(18,2) NOT NULL,
CONSTRAINT FK_sales_item_invoice FOREIGN KEY(sales_invoice_id) REFERENCES dbo.m_sales_invoice(id), CONSTRAINT FK_sales_item_inspection FOREIGN KEY(inspection_form_id) REFERENCES dbo.m_inspectionform(id));
CREATE UNIQUE INDEX UX_sales_item_inspection ON dbo.m_sales_invoice_item(inspection_form_id);
END;
