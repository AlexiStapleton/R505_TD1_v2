La base de données est configurée sur le serveur de M. Damas, il n'y a donc aucune configuration à effectuer.

1 - Est-ce que mon application respecte les principes SOLID?

  S - Single Responsibility Principle -> Une responsabilité par classe
  
    Les entités ont une seule responsabilité qui est de représenter les données de la base.  
    Les contrôleurs s'occupent uniquement de l'API (recevoir les requêtes et renvoyer des réponses).  
    Les managers devraient gérer uniquement l'accès à la base de données mais effectuent aussi la logique HTTP.
  
  O - Open/Closed Principle -> Code extensible sans modification
  
    Création d'une interface IDataRepository et d’une classe générique CRUDManager pour la logique.  
    Cela permet d'ajouter très facilement de nouveaux managers sans modifier le code existant.  
    C'est donc bien ouvert à l'extension et fermé à la modification.
  
  L - Liskov Substitution Principle
  
    Les classes spécifiques héritent du CRUDManager et respectent le contrat.  
    Les instances CRUDManager<Entity> sont donc remplacées par EntityManager sans casser le fonctionnement.
  
  I - Interface Segregation Principle
  
    L'interface IDataRepository mélange la gestion des données et la gestion de la logique HTTP.  
    Cela force toutes les implémentations à dépendre d’ASP.NET Core alors qu’un repository ne devrait  
    s’occuper que d’accès aux données.
  
  D - Dependency Inversion Principle
  
    Les contrôleurs dépendent d'IDataRepository et ne dépendent pas directement des implémentations EntityManager.  
    Permet de remplacer un manager par un Mock.

2 - Si vous ne les avez pas appliqués dans votre code, quelles améliorations
  pourriez-vous mettre en place pour améliorer la qualité du code ?

    - Séparer la logique de la base et la logique HTTP dans les managers :  
      C'est au contrôleur de choisir s'il faut renvoyer un NotFound, BadRequest, etc.

    - Ajouter les fonctions de filtre et de tri dans le front :  
      J'ai ajouté une fonction Filter mais je ne l'utilise pas car je n'ai pas eu le temps de l'implémenter.  
      Ce sont des fonctionnalités essentielles pour l'expérience utilisateur.

    - Gestion des photos :  
      Je n'ai pas encore implémenté la logique pour uploader et stocker les images.

3 - Si vous avez appliqué des améliorations dans votre code, lesquelles sont-elles et que permettent-elles  
  d’améliorer en termes de qualité ?

    - Création d'un manager générique (CRUDManager) :  
      Évite la duplication de code et factorise les opérations courantes.  

      Création simple de nouveaux managers.

    - Utilisation d'AutoMapper :  
      Permet de rendre la gestion des DTOs très simple et centralise la logique de mapping.  

      Réduction de code répétitif, code avec une meilleure lisibilité.

    - GenericViewModel dans Blazor :  
      Même logique que pour les managers, cela factorise le code.  
      Réutilisation, clarté et facilité d’évolution.

Les dépendances :  
   > AutoMapper                                               12.0.1        
   > AutoMapper.Extensions.Microsoft.DependencyInjection      12.0.1     
   > Microsoft.EntityFrameworkCore                            9.0.4       
   > Microsoft.EntityFrameworkCore.Design                     9.0.4        
   > Microsoft.EntityFrameworkCore.Sqlite                     8.0.20      
   > Microsoft.EntityFrameworkCore.SqlServer                  8.0.20     
   > Microsoft.EntityFrameworkCore.Tools                      9.0.4        
   > Microsoft.VisualStudio.Web.CodeGeneration.Design         8.0.7      
   > Npgsql.EntityFrameworkCore.PostgreSQL                    9.0.4        
   > Npgsql.EntityFrameworkCore.PostgreSQL.Design             1.1.0      
   > Swashbuckle.AspNetCore                                   6.6.2       

Project 'R505_TD1_v2.Tests' has the following package references  
   [net8.0]:  
   Top-level Package                                          Requested                                                                                           
   > AutoMapper                                               12.0.1      
   > AutoMapper.Extensions.Microsoft.DependencyInjection      12.0.1      
   > JetBrains.Annotations                                    2025.2.2   
   > Microsoft.EntityFrameworkCore.InMemory                   9.0.9       
   > Microsoft.NET.Test.Sdk                                   17.14.1   
   > Microsoft.Playwright.NUnit                               1.55.0      
   > Moq                                                      4.20.72     
   > MSTest.TestAdapter                                       3.10.4    
   > MSTest.TestFramework                                     3.10.4  
   > Npgsql.EntityFrameworkCore.PostgreSQL                    9.0.4      
   > NUnit                                                    4.4.0        

Project 'ClientBlazorAPI' has the following package references  
   [net8.0]:  
   Top-level Package                                               Requested                                                                                       
   > AutoMapper.Extensions.Microsoft.DependencyInjection           12.0.1      
   > Microsoft.AspNetCore.Components.WebAssembly                   8.0.20       
   > Microsoft.AspNetCore.Components.WebAssembly.DevServer         8.0.20    
   > Microsoft.EntityFrameworkCore                                 9.0.4         
   > Microsoft.NET.ILLink.Tasks                              (A)   [8.0.20, )   
   > Microsoft.NET.Sdk.WebAssembly.Pack                      (A)   [8.0.20, )  
   > Npgsql.EntityFrameworkCore.PostgreSQL                         9.0.4  
