
# Projet Citoyens — Ville de Trois-Rivières

## Table des matières

- Présentation du projet
- Objectifs du projet
- Membres de l'équipe
- Fonctionnalités
- Technologies utilisées
- Architecture du projet
- Base de données
- Installation et configuration
- Sécurité de l'application
- Gestion du code source
- Méthodologie de travail
- Assurance qualité
- Aperçu de l'application
- Journal d'utilisation de l'intelligence artificielle
- Perspectives d'amélioration
- Remerciements

---

## 1. Présentation du projet

Le projet Citoyens est une application Web développée dans
le cadre du cours Projet d'intégration – Phase I du
programme Techniques de l'informatique au Cégep de
Trois-Rivières, durant la session d'automne 2026.

Ce projet s'inscrit dans une collaboration pédagogique
entre le Cégep de Trois-Rivières et la Ville de
Trois-Rivières, visant à rapprocher les étudiants de la
réalité professionnelle du développement logiciel en
milieu municipal.

L'application a pour objectif de favoriser l'engagement
citoyen en proposant une plateforme centralisée permettant
aux citoyens de consulter les activités municipales,
de s'y inscrire et de soumettre leurs propres propositions
d'activités.

Elle offre également une interface administrative
permettant aux responsables municipaux de gérer les
activités, les inscriptions et les demandes citoyennes.

---

## 2. Objectifs du projet

### Objectifs fonctionnels

- Favoriser la participation des citoyens à la vie
  communautaire de Trois-Rivières.
- Centraliser les activités et événements municipaux.
- Simplifier la consultation et la recherche d'activités.
- Faciliter le processus d'inscription aux activités.
- Permettre aux citoyens de proposer de nouvelles activités.
- Faciliter la gestion des activités par les administrateurs.
- Assurer un suivi des inscriptions et des demandes.
- Offrir une expérience utilisateur intuitive et accessible.

### Objectifs pédagogiques

- Mettre en pratique les connaissances acquises durant
  la formation en informatique.
- Développer une application Web avec C# et Blazor.
- Travailler dans un environnement de développement
  collaboratif.
- Appliquer les principes de la méthodologie agile.
- Respecter les bonnes pratiques de développement logiciel.
- Collaborer avec un commanditaire réel.
- Utiliser l'intelligence artificielle de manière
  responsable et transparente.

---

## 3. Membres de l'équipe

| Membre | Contribution principale |
| --- | --- |
| Nikita Silue | Développement Web, UX/UI, interfaces citoyennes et administratives |
| Rokhaya Diagne | Dévellopeuse backend  |
| Malek Ezzedinni | Developpeur backend |
| Méallan Millot |  Developpeur backend |

**Établissement :** Cégep de Trois-Rivières

**Partenaire :** Ville de Trois-Rivières

**Session :** Automne 2026

**Cours :** Projet d'intégration – Phase I

---

## 4. Fonctionnalités de l'application

### 4.1 Espace citoyen

#### Page d'accueil

La page d'accueil constitue le point d'entrée principal
de l'application.

Elle permet aux citoyens de :

- Découvrir les activités disponibles.
- Consulter les informations principales des activités.
- Visualiser les prochaines activités.
- Consulter les activités passées.
- Accéder à la liste complète des activités.
- Accéder au formulaire de proposition d'activité.

Les interfaces sont conçues en tenant compte de
l'identité visuelle de la Ville de Trois-Rivières.

#### Consultation des activités

Les citoyens peuvent consulter les activités proposées
sur la plateforme.

Les informations affichées peuvent comprendre :

- Le titre de l'activité.
- Une image représentative.
- La description.
- La date et l'heure.
- Le lieu.
- La capacité maximale.
- Le nombre de places restantes.
- Le statut de l'activité.
- Les modalités d'inscription.

#### Recherche d'activités

Une fonctionnalité de recherche permet aux citoyens de
retrouver les activités à partir de mots-clés.

La recherche est conçue pour prendre en compte les
activités disponibles dans la source de données de
l'application, notamment les nouvelles activités créées
ou approuvées par un administrateur.

#### Page de détails d'une activité

Chaque activité possède une page de détails permettant
d'obtenir des informations complémentaires.

Cette page comprend notamment :

- Une présentation détaillée de l'activité.
- Les informations relatives à son déroulement.
- Le nombre de places disponibles.
- Les modalités de participation.
- Une carte de localisation lorsque cela est applicable.
- Un accès à l'inscription.

Les informations facultatives sont affichées uniquement
lorsqu'elles sont renseignées afin de conserver une
interface adaptée aux différents types d'activités.

#### Inscription à une activité

Le citoyen peut soumettre une demande d'inscription
à une activité disponible.

Le processus comprend :

1. La consultation de l'activité.
2. L'accès au formulaire d'inscription.
3. La saisie des informations nécessaires.
4. La soumission de la demande.
5. La vérification de l'adresse courriel.
6. Le suivi de la demande d'inscription.

Le système tient compte de la capacité de l'activité
et des inscriptions afin de gérer les places disponibles.

#### Proposition d'une activité

Les citoyens peuvent également proposer de nouvelles
activités à la municipalité.

La demande est transmise au système pour vérification
et traitement par un administrateur autorisé.

Une demande approuvée peut ensuite être publiée sur
la plateforme et devenir accessible aux citoyens.

---

### 4.2 Espace administratif

L'application dispose d'un espace administratif
permettant aux utilisateurs autorisés de gérer
les activités et les demandes citoyennes.

#### Authentification

L'accès à l'espace administratif est protégé par
un système d'authentification.

Les fonctionnalités accessibles dépendent du rôle
attribué à l'utilisateur connecté.

#### Tableau de bord administratif

Le tableau de bord centralise les informations
relatives aux activités.

Il présente notamment :

- L'identifiant de l'activité.
- Le titre.
- La date et l'heure.
- Le lieu.
- La capacité maximale.
- Le nombre d'inscrits.
- Le nombre de places restantes.
- Le statut.
- Les actions disponibles.

Afin de faciliter la gestion des activités, le
tableau de bord comprend également :

- Une pagination de 10 activités par page.
- Une recherche par mots-clés.
- Un filtre par statut.
- Des indicateurs visuels de disponibilité.
- Des actions adaptées aux permissions de l'utilisateur.

#### Gestion des activités

Selon son rôle, un administrateur peut :

- Consulter les activités.
- Consulter les détails d'une activité.
- Créer une nouvelle activité.
- Modifier une activité existante.
- Supprimer une activité.
- Consulter les demandes d'activités citoyennes.
- Approuver ou rejeter une demande.

#### Gestion des inscriptions

L'interface administrative permet de consulter les
inscriptions associées à une activité.

Elle permet notamment de :

- Consulter les informations des participants.
- Identifier les inscriptions en attente.
- Confirmer les inscriptions selon les règles établies.
- Suivre les inscriptions confirmées.
- Consulter le nombre de places restantes.

#### Gestion des statuts

Les statuts permettent d'identifier rapidement
l'état des activités.

| Statut | Description | Couleur |
| --- | --- | --- |
| Ouverte | Activité à venir avec des places disponibles | Vert |
| Passée | Activité dont la date est dépassée | Jaune |
| Complet | Activité ne disposant plus de places | Rouge |
| Annulée | Activité ayant été annulée | Selon l'interface |

L'affichage des statuts tient compte de la date,
de la capacité et de l'état de l'activité.

---

## 5. Technologies utilisées

| Technologie | Utilisation |
| --- | --- |
| C# | Développement de la logique applicative |
| .NET | Environnement de développement |
| Blazor | Développement des interfaces Web |
| Razor | Création des composants et pages |
| HTML | Structure des interfaces |
| CSS | Mise en forme et identité visuelle |
| MySQL | Gestion et stockage des données |
| SQL | Manipulation des données |
| Mailtrap | Tests et gestion des courriels |
| Git | Gestion des versions du code |
| GitHub | Hébergement et collaboration |
| DataGrip | Consultation et gestion de la base de données |
| Visual Studio / VS Code | Développement de l'application |
| ChatGPT | Assistance au développement et au débogage |

---

## 6. Architecture du projet

L'application repose sur une organisation modulaire
permettant de séparer les interfaces utilisateur,
la logique applicative, les modèles de données et
les services.

Cette séparation facilite la maintenance,
la compréhension du code et l'évolution du projet.

### Organisation générale

Les principaux éléments du projet sont :

- Components : composants et interfaces Blazor.
- Pages : pages citoyennes et administratives.
- Layouts : structures communes des interfaces.
- Models : représentation des données de l'application.
- Services : logique applicative et services métiers.
- Interfaces : contrats définissant les services.
- Services Email : gestion des courriels et des jetons.
- wwwroot : ressources statiques, styles et images.

### Principaux services

| Service | Responsabilité |
| --- | --- |
| IActiviteService | Consultation et gestion des activités |
| IActivityRequestService | Gestion des demandes citoyennes |
| IInscriptionService | Gestion des demandes d'inscription |
| IInscriptionVerificationTokenService | Vérification des inscriptions par jeton |

Les interfaces de services permettent de séparer
les responsabilités et de limiter le couplage entre
les différents composants de l'application.

### Principales pages

#### Pages citoyennes

- Home.razor
- DetailsActivites.razor
- Inscription.razor
- DemandeActivite.razor

#### Pages administratives

- Page de connexion administrative.
- Tableau de bord administratif.
- Page de création d'activité.
- Page de modification d'activité.
- Page de détails administratifs.
- Page de gestion des inscrits.
- Page des demandes d'activités en attente.

Les interfaces administratives et citoyennes sont
organisées selon des parcours utilisateurs distincts.

---

## 7. Base de données

L'application utilise une base de données relationnelle
pour assurer la persistance des informations.

### Principales entités

| Entité | Description |
| --- | --- |
| Activites | Informations relatives aux activités |
| Citoyens | Informations relatives aux citoyens |
| Inscriptions | Inscriptions des citoyens aux activités |
| Utilisateurs | Comptes des utilisateurs administratifs |
| ActivityRequest | Demandes d'activités citoyennes |
| LogAudits | Informations de suivi et de journalisation |

### Relations principales

- Une activité peut être associée à plusieurs inscriptions.
- Un citoyen peut effectuer plusieurs inscriptions.
- Une inscription est associée à un citoyen et une activité.
- Une demande d'activité peut faire l'objet d'une décision
  administrative.
- Les comptes administratifs disposent de permissions
  selon leurs rôles.

### Gestion des places disponibles

Le nombre de places restantes est déterminé en tenant
compte de la capacité maximale de l'activité et des
inscriptions comptabilisées selon les règles d'affaires.

Principe général :

    Places restantes = Capacité maximale - Inscriptions comptabilisées

Cette logique permet de fournir une information
actualisée aux citoyens et aux administrateurs.

Les règles d'affaires doivent empêcher les inscriptions
au-delà de la capacité maximale d'une activité.

---

## 8. Installation et configuration

### 8.1 Prérequis

Avant de lancer le projet, il est nécessaire de disposer
des éléments suivants :

- Le SDK .NET correspondant à la version du projet.
- Git.
- Un environnement de développement compatible avec Blazor.
- Un serveur MySQL.
- Un outil de gestion de base de données.
- Une configuration SMTP pour tester l'envoi des courriels.

### 8.2 Configuration des courriels

L'application utilise un service SMTP pour assurer
les fonctionnalités nécessitant l'envoi de courriels.

La configuration nécessite notamment :

- L'adresse du serveur SMTP.
- Le port SMTP.
- Les identifiants de connexion.
- L'adresse d'expédition.
- Les clés de génération des jetons de vérification.

Mailtrap est utilisé dans l'environnement de
développement afin de tester l'envoi des courriels.

Les identifiants SMTP et les clés secrètes ne doivent
pas être publiés dans le dépôt GitHub.

### 8.3 Compiler le projet

```bash
dotnet build
```

### 8.4 Lancer l'application

```bash
dotnet run
```

Pour utiliser le rechargement automatique durant
le développement :

```bash
dotnet watch
```

Ouvrir ensuite dans le navigateur l'adresse locale
indiquée dans le terminal.



## 9. Sécurité de l'application

### Authentification et autorisation

L'application utilise un système de contrôle d'accès
basé sur les rôles et les politiques d'autorisation.

### Rôles administratifs

| Rôle | Responsabilités générales |
| --- | --- |
| Modérateur | dashboard, details, export CSV des inscrits. Ne peux créer, modifier, supprimer ni export des activités. |
| Gestionnaire | dashboard, details, export CSV des inscrits, |
| SuperAdmin | Administration avancée et suppression des activités |

Les actions sont accessibles selon les permissions
associées à chaque rôle.

Les interfaces utilisent notamment des mécanismes
d'autorisation tels que :

- AuthorizeView.
- Les attributs Authorize.
- Les politiques d'autorisation.
- Les restrictions basées sur les rôles.

### Vérification des inscriptions

Le processus de vérification des inscriptions repose
sur des jetons associés aux informations nécessaires
à la validation.

Le service de vérification des inscriptions utilise
une durée d'expiration de 24 heures.

### Protection des informations sensibles

Les bonnes pratiques suivantes sont prises en compte :

- Ne pas publier les mots de passe dans GitHub.
- Ne pas publier les identifiants SMTP.
- Protéger les clés secrètes utilisées par les services.
- Restreindre l'accès aux fonctionnalités administratives.
- Valider les informations saisies dans les formulaires.
- Vérifier les autorisations avant les opérations sensibles.

---

## 10. Gestion du code source

Le projet utilise Git et GitHub afin de faciliter
la collaboration entre les membres de l'équipe.

### Organisation des branches

| Branche | Utilisation |
| --- | --- |
| MAIN | Version principale de l'application |
| DEV | Intégration des modifications de développement |
| Branches individuelles | Développement des fonctionnalités par les membres |

### Processus de développement

1. Sélectionner une tâche à réaliser.
2. Travailler sur une branche individuelle.
3. Développer et tester les modifications.
4. Effectuer un commit avec un message explicite.
5. Intégrer les modifications dans la branche DEV.
6. Résoudre les éventuels conflits.
7. Effectuer les vérifications nécessaires.
8. Fusionner les modifications vers MAIN.

Les fichiers générés automatiquement lors de la
compilation, notamment les dossiers bin et obj,
doivent être exclus du contrôle de version.

---

## 11. Méthodologie de travail

Le développement du projet s'inscrit dans une
démarche agile inspirée de Scrum.

Cette méthodologie permet de répartir les tâches
entre les membres de l'équipe et de développer
progressivement les fonctionnalités.

Les principales pratiques sont :

- Identification des besoins du commanditaire.
- Définition des fonctionnalités à développer.
- Répartition des responsabilités.
- Utilisation d'un tableau Kanban.
- Développement incrémental.
- Communication entre les membres.
- Intégration progressive des fonctionnalités.
- Correction des problèmes rencontrés.
- Tests et amélioration continue.

GitHub permet de centraliser le code source et
de faciliter le suivi des modifications effectuées
par les différents membres.

---

## 12. Assurance qualité

L'assurance qualité vise à vérifier que l'application
répond aux besoins fonctionnels et aux règles
d'affaires définies dans le cadre pédagogique.

### Principaux scénarios de validation

| Fonctionnalité | Résultat attendu |
| --- | --- |
| Consultation des activités | Les activités disponibles sont accessibles |
| Recherche citoyenne | Les activités correspondant aux mots-clés sont affichées |
| Nouvelle activité publiée | L'activité est accessible dans la liste et la recherche |
| Détails d'une activité | Les informations correspondent à l'activité sélectionnée |
| Inscription | La demande est enregistrée correctement |
| Vérification par courriel | Le lien permet de vérifier l'inscription |
| Capacité maximale | Les inscriptions ne dépassent pas la capacité |
| Activité complète | Le bouton d'inscription est désactivé et indique Complet |
| Demande citoyenne | La demande est transmise pour traitement |
| Approbation | Une demande approuvée peut être publiée |
| Pagination | Un maximum de 10 activités est affiché par page |
| Filtre administratif | Les activités correspondent au statut sélectionné |
| Authentification | Seuls les utilisateurs autorisés accèdent à l'administration |
| Autorisation | Les actions disponibles correspondent au rôle connecté |

Ces scénarios constituent les critères de validation
fonctionnelle de l'application.

### Règles d'affaires obligatoires

Conformément au cadre pédagogique :

- Le nombre de places restantes doit être affiché
  dynamiquement sur la page de détails.
- Le bouton d'inscription doit être visible et accessible
  lorsque l'inscription est possible.
- Une inscription doit diminuer exactement d'une unité
  le nombre de places disponibles.
- Lorsque le nombre de places atteint zéro, le bouton
  doit être désactivé et afficher la mention Complet.

---



## 14. Journal d'utilisation de l'intelligence artificielle

### NIKITA
### 14.1 Introduction

Dans le cadre du projet Citoyens, l'intelligence
artificielle générative a été utilisée comme outil
d'assistance au développement logiciel.

Son utilisation avait principalement pour objectifs :

- Faciliter la compréhension de certaines notions.
- Résoudre des problèmes techniques.
- Améliorer les interfaces utilisateur.
- Optimiser les fonctionnalités existantes.
- Faciliter la gestion du code source.
- Identifier des pistes de correction.

**Outil utilisé :** ChatGPT — OpenAI.

L'intelligence artificielle constitue un outil
complémentaire au travail des développeurs et
ne remplace pas la compréhension du code.

---

### Exemple 1 — Amélioration des interfaces utilisateur

**Date :** 10 novembre 2026

**Contexte :**

Amélioration de la présentation des interfaces
citoyennes afin de respecter l'identité visuelle
de la Ville de Trois-Rivières.

**Prompt initial (reformulé) :**

> Comment améliorer la présentation des cartes
> d'activités, le positionnement du logo et les
> boutons tout en respectant le design existant ?

**Résultat fourni par l'IA :**

Proposition de modifications CSS et Razor permettant
d'améliorer l'alignement, les espacements, les couleurs
et la présentation des composants.

**Validation humaine :**

Les propositions ont été adaptées à la structure
des composants existants et aux besoins visuels
du projet. La vérification porte sur le rendu
des interfaces dans le navigateur et leur cohérence
avec l'identité graphique municipale.

---

### Exemple 2 — Page de détails d'une activité

**Date :** 24 novembre 2026

**Contexte :**

La page de détails devait être adaptée à plusieurs
types d'activités sans afficher des informations
inutiles ou non renseignées.

**Prompt initial (reformulé) :**

> Modifier la page de détails afin qu'elle puisse
> être utilisée pour toutes les activités, masquer
> les champs facultatifs lorsqu'ils sont vides et
> améliorer la présentation des informations.

**Résultat fourni par l'IA :**

Proposition de conditions d'affichage dans le code
Razor et d'une réorganisation des informations
présentées aux citoyens.

**Validation humaine :**

La structure proposée a été adaptée aux propriétés
du modèle Activite. La validation consiste à
vérifier le rendu avec plusieurs types d'activités
et différentes informations facultatives.

---

### Exemple 3 — Pagination du tableau de bord

**Date :** 24 novembre 2026

**Contexte :**

Le tableau de bord administratif devait faciliter
la consultation d'un nombre important d'activités.

**Prompt initial (reformulé) :**

> Ajouter une pagination au tableau de bord afin
> d'afficher 10 activités par page avec des boutons
> de navigation et le numéro de la page actuelle.

**Résultat fourni par l'IA :**

Proposition d'une logique de pagination en C#
utilisant les méthodes Skip() et Take() ainsi que
le calcul du nombre total de pages.

**Validation humaine :**

La logique a été adaptée à la collection d'activités
du tableau de bord.

Les points de contrôle sont :

- Le maximum de 10 activités par page.
- Le calcul correct du nombre total de pages.
- Les limites de navigation.
- La présentation des boutons.
- La compatibilité avec les filtres administratifs.

---

### Exemple 4 — Gestion automatique des statuts

**Date :** 24 novembre 2026

**Contexte :**

Les administrateurs devaient pouvoir identifier
rapidement les activités ouvertes, passées ou
complètes.

**Prompt initial (reformulé) :**

> Comment afficher automatiquement le statut
> d'une activité en fonction de sa date et du
> nombre de places restantes avec une couleur
> différente pour chaque statut ?

**Résultat fourni par l'IA :**

Proposition d'une logique conditionnelle permettant
de déterminer le statut d'une activité et de lui
associer une classe CSS.

**Validation humaine :**

Les conditions ont été adaptées aux règles
d'affaires du projet.

Les couleurs et les statuts sont vérifiés en
fonction des dates, de la capacité et des
inscriptions associées aux activités.

---

### Exemple 5 — Résolution d'une erreur SMTP

**Date :** 25 novembre 2026

**Contexte :**

Le service d'envoi des courriels rencontrait une
erreur de connexion au serveur SMTP de Mailtrap.

**Prompt initial (reformulé) :**

> Pourquoi le serveur SMTP retourne-t-il l'erreur
> "The SMTP server has unexpectedly disconnected"
> alors que l'envoi fonctionne sur un autre
> ordinateur ?

**Résultat fourni par l'IA :**

Identification de plusieurs pistes de diagnostic :

- Vérification des paramètres SMTP.
- Vérification du port et du chiffrement.
- Comparaison des configurations locales.
- Vérification de la connexion au serveur Mailtrap.

**Validation humaine :**

Les pistes proposées ont servi à orienter le
diagnostic et à identifier les paramètres
à vérifier dans l'environnement de développement.

La résolution définitive doit être confirmée par
un test réel d'envoi et de réception.

---

### Exemple 6 — Correction de la recherche citoyenne

**Date :** 27 novembre 2026

**Contexte :**

La recherche ne permettait pas de retrouver certaines
activités nouvellement créées ou approuvées, alors
qu'elles étaient visibles dans la liste des activités.

**Prompt initial (reformulé) :**

> Il y a une recherche d'activités, mais elle fonctionne
> seulement pour les activités déjà existantes dans
> la base de données. Fais en sorte que toutes les
> activités puissent être recherchées, y compris
> celles nouvellement créées et approuvées.

**Résultat fourni par l'IA :**

Analyse du fonctionnement de la recherche existante
et proposition d'une correction permettant de
prendre en compte les activités issues de la source
de données dynamique.

**Validation humaine :**

La solution proposée a été adaptée aux services
et aux données utilisés par l'application.

Les scénarios de validation comprennent :

- La recherche d'une activité existante.
- La recherche d'une nouvelle activité.
- La recherche d'une activité issue d'une demande
  citoyenne approuvée.
- Le respect des conditions de publication.

---

### Exemple 7 — Recherche et filtres administratifs

**Date :** 27 novembre 2026

**Contexte :**

Le tableau de bord nécessitait des outils permettant
aux administrateurs de retrouver rapidement les
activités recherchées.

**Prompt initial :**

> pour le dashboard admin, on va mettre eun filtre
> aussi pour les status, une recherche avce des
> mots cles pour facilitter la recherche aussi
> a l'admin

**Résultat fourni par l'IA :**

Proposition d'un champ de recherche par mots-clés,
d'un filtre par statut et d'une logique de
filtrage adaptée au tableau de bord.

**Validation humaine :**

La présentation des champs a été ajustée manuellement,
notamment leur largeur, afin de conserver une
cohérence avec l'interface administrative.

La validation fonctionnelle porte sur la recherche,
les filtres et leur interaction avec la pagination.

---

### Exemple 8 — Résolution des conflits Git

**Date :** 27 novembre 2026

**Contexte :**

Des conflits sont apparus lors de la fusion de la
branche DEV vers MAIN. Certaines fonctionnalités
des deux branches devaient être conservées.

**Prompt initial (reformulé) :**

> Comment résoudre les conflits entre DEV et MAIN
> tout en conservant le bouton Voir toutes les
> activités de MAIN et le bouton Faire une demande
> d'activité de DEV ?

**Résultat fourni par l'IA :**

Explication du fonctionnement des conflits Git
et proposition d'une méthode de résolution manuelle
permettant de conserver les modifications utiles.

Des explications ont également été fournies
concernant les conflits liés aux fichiers générés
automatiquement lors de la compilation.

**Validation humaine :**

Les fonctionnalités à conserver ont été choisies
manuellement selon les besoins du projet.

La validation finale repose sur la vérification
du code fusionné, des fonctionnalités présentes
et de la compilation de l'application.

---

### 14.2 Synthèse de l'utilisation de l'IA

| Domaine | Utilisation |
| --- | --- |
| UX/UI | Amélioration des interfaces et du CSS |
| Blazor | Assistance sur le code Razor et C# |
| Logique d'affaires | Gestion des statuts et des activités |
| Administration | Pagination, recherche et filtres |
| Débogage | Diagnostic des erreurs SMTP |
| Base de données | Compréhension des opérations SQL |
| Git | Résolution des conflits et gestion des branches |
| Documentation | Assistance à la rédaction technique |

### 14.3 Responsabilité et validation humaine

L'utilisation de l'intelligence artificielle
s'inscrit dans une démarche de transparence
et de responsabilité.

Les propositions de code doivent être :

- Lues et comprises avant leur intégration.
- Adaptées à l'architecture existante.
- Vérifiées selon les règles d'affaires.
- Testées dans l'environnement de développement.
- Vérifiées au niveau de la compilation.
- Évaluées selon les besoins des utilisateurs.

Les développeurs demeurent responsables du code
source final, de son fonctionnement, de sa qualité
et de sa maintenabilité.

Les exemples présentés documentent principalement
les interventions de Nikita Silue sur le projet.

Les autres membres de l'équipe peuvent compléter
ce journal avec leurs propres exemples d'utilisation
de l'intelligence artificielle.

---

## 15. Perspectives d'amélioration

Dans le cadre d'une évolution future de l'application,
plusieurs améliorations peuvent être envisagées.

### Liste d'attente intelligente

Permettre aux citoyens de rejoindre une liste
d'attente lorsqu'une activité est complète.

Le fonctionnement envisagé comprend :

- L'enregistrement des citoyens en attente.
- La gestion de l'ordre de priorité.
- L'envoi d'une invitation lorsqu'une place se libère.
- Une durée limitée pour accepter l'invitation.
- Le passage automatique au citoyen suivant.
- La conservation d'un historique.
- La prévention des invitations multiples.

### Notifications

Améliorer la communication avec les citoyens
grâce à des notifications concernant :

- Les confirmations d'inscription.
- Les modifications d'activités.
- Les annulations.
- Les demandes approuvées ou rejetées.
- Les places nouvellement disponibles.

### Autres améliorations possibles

- Amélioration de l'accessibilité numérique.
- Optimisation des performances.
- Ajout de statistiques administratives.
- Amélioration des critères de recherche.
- Ajout de tests automatisés.
- Renforcement de la sécurité.
- Optimisation de l'expérience sur les appareils mobiles.

---

## 16. Conclusion

Le projet Citoyens représente une expérience
d'intégration des connaissances acquises durant
la formation en Techniques de l'informatique.

Il permet de mettre en pratique le développement
Web, la gestion des bases de données, la conception
d'interfaces, la sécurité applicative et le travail
collaboratif.

Ce projet s'inscrit dans une volonté de proposer
une solution numérique favorisant l'engagement
citoyen et facilitant la gestion des activités
municipales.

Il constitue également une occasion de découvrir
les exigences d'un environnement professionnel
et de collaborer autour d'une problématique réelle.

---

## 17. Remerciements

Nous remercions la Ville de Trois-Rivières ainsi
que le Cégep de Trois-Rivières pour leur
collaboration dans la réalisation de ce projet.

Nous remercions également les enseignants,
les mentors techniques et les personnes ayant
contribué à l'accompagnement de l'équipe tout
au long du développement.

---

**Projet Citoyens — Automne 2026**

Cégep de Trois-Rivières × Ville de Trois-Rivières

Projet réalisé dans un cadre pédagogique.
