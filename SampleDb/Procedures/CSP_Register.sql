CREATE PROCEDURE [AppUser].[CSP_Register]
	@Nom NVARCHAR(50), 
    @Prenom NVARCHAR(50), 
    @Email NVARCHAR(384), 
    @Passwd BINARY(64)
AS
BEGIN
	INSERT INTO Utilisateur (Nom, Prenom, Email, Passwd) VALUES (@Nom, @Prenom, @Email, dbo.CSF_HashPasswd(@Passwd));
END