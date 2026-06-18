/*
Modèle de script de post-déploiement							
--------------------------------------------------------------------------------------
 Ce fichier contient des instructions SQL qui seront ajoutées au script de compilation.		
 Utilisez la syntaxe SQLCMD pour inclure un fichier dans le script de post-déploiement.			
 Exemple :      :r .\monfichier.sql								
 Utilisez la syntaxe SQLCMD pour référencer une variable dans le script de post-déploiement.		
 Exemple :      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

-- Créer un login avec Mot de passe
IF NOT EXISTS (SELECT * FROM sys.syslogins WHERE [name] = N'SampleDbLogin')
BEGIN
    CREATE LOGIN [SampleDbLogin] WITH PASSWORD = 'gbeshhaRep{oiunlYpa12trmmsFT7_&#$!~<zk_ofr|zc4zu';
END

IF NOT EXISTS (SELECT * FROM sys.sysusers WHERE [name] = N'SampleDbLogin')
BEGIN
    -- Créer un utilisateur associé au login
    CREATE User SampleDbLogin FOR LOGIN SampleDbLogin;

    -- Donner les droits à l'utilisateur sur la DB
    GRANT EXECUTE ON SCHEMA::[AppUser] TO SampleDbLogin;
END