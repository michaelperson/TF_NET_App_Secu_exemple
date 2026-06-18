CREATE PROCEDURE [AppUser].[CSP_Login]
	@Email NVARCHAR(384),
	@Passwd BINARY(64)
AS
BEGIN
	SELECT [Id], [Nom], [Prenom], [Email] FROM Utilisateur WHERE Email = @Email AND Passwd = dbo.CSF_HashPasswd(@Passwd)
	RETURN 0
END
