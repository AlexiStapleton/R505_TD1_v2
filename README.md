1 - Est-ce que mon application respect les principes SOLID?

  S - Single Responsibility Principle -> Une responsabilité par classe
  
    Les Entités ont une seule responsablilité qui est de représenter les données de la base
    Les contrôleurs s'occupent que de l'api (recevoir les requêtes et renvoyer des réponses.
    Les managers devraient gérer que l'accès à la base de données  mais effectue aussi la logique HTTP.
  
  O - Open/Closed Primcipe -> Code extensible sans modification
  
    Création d'une interface IDataRepository et un classe Génerique CRUDManager pour la logique.
    Cela Permet d'ajouter très facilement de nouveaux manager sans modifier le code existant.
    C'est donc bien ouvert à l'extension et fermé à la modification.
  
  L - Liskov Substitution Principle
  
    Les classes spécifiques héritent du CRUDManager et respect le contrat.
    Les Instance CRUDManager<Entity> sont donc remplacé par EntityManager sans casser le fonctionnement
  
  I - Interface Segregation Principle
  
    L'interface IDataRepository mélange la gestion des données  et la gestion de la logique HTTP
    Cela force toutes les implémentations à dépendre d’ASP.NET Core alors qu’un repository ne devrait 
    s’occuper que d’accès aux données.
  
  D - Dependency Inversion Principle
  
    Les Contrôleurs dépendent d'IDataRepository et ne dépendent directement des implémentations EntityManager.
    Permet de remplacer un manager par un Mock

2 - Si vous ne les avez pas appliqués dans votre code, quelles améliorations
  pourriez-vous mettre en place pour améliorer la qualité du code ?

    - Séparer la logique de la base et la logique HTTP dans les Managers :
      C'est au contrôleur de choisir s'il faut renvoyer un NotFound, BadRequest, etc...

    - Ajouter les fonctions de filtre et de tris dans le Front:
      J'ai ajouté un fonction Filter mais je ne l'utilise pas car je n'ai pas eu le temps de l'implémenter mais 
      c'est des fonctionnalitées essentiel pour l'expérience utilisateur.

    - Gestion des photos :
      Je n'ai pas encore implémenté  la logique pour upload et stocker les images.

3 - Si vous avez appliqué des améliorations dans votre code, lesquelles sont-elles et que permettent-elles 
  d’améliorer en termes de qualité ?

    - Création d'un manager Générique (CRUDManager):
      Évite la duplication de code et factorise les opérations courantes.

      Création simple de nouveaux manager

    - Utilisation d'AutoMapper :
      Permet de rendre la gestion des DTOs très simple et centralise la logique de mapping

      Réduction de code répétitif, code avec une meilleure lisibilité.

    - GenericViewModel dans blazor :
      Même logique que pour les managers, cela facorise le code.
      Réutilisation, clareté et facilité d'e2volution.

Les Dependances :
  AutoMapper 12.0.1
  Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.20
  Microsoft.EntityFrameworkCore 9.0.4
  Microsoft.EntityFrameworkCore.Design 9.0.4
  Microsoft.EntityFrameworkCore.Tools 9.0.4
  Microsoft.NET.Test.Sdk 17.14.1
  Microsoft.VisualStudio.Web.CodeGeneration.Design 

      
  
