SET NOCOUNT ON;

DECLARE @MenuId INT;

SELECT @MenuId = id
FROM dbo.m_menu
WHERE LOWER(LTRIM(RTRIM(title))) IN (N'chemical inward', N'chemical inword')
   OR LOWER(LTRIM(RTRIM(path_name))) IN (N'/chemical-inward', N'/chemical-inword');

IF @MenuId IS NOT NULL
BEGIN
    DELETE FROM dbo.role_menu_permission_transaction WHERE menu_id = @MenuId;
    DELETE FROM dbo.m_menu WHERE id = @MenuId;
END;
