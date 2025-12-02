# 🚀 Guide de Démarrage Rapide - EcoTrack

## Installation et Configuration

### 1. Prérequis Système

**Windows:**
- Windows 10/11 (version 1809 ou supérieure)
- Visual Studio 2022 (v17.8 ou supérieur)
- .NET 8.0 SDK
- Android SDK (API 24+)

**macOS:**
- macOS 12 Monterey ou supérieur
- Visual Studio 2022 pour Mac ou Visual Studio Code
- .NET 8.0 SDK
- Xcode 14+ (pour iOS)

**Linux:**
- Distribution supportée (Ubuntu 20.04+, Fedora, etc.)
- Visual Studio Code avec C# Dev Kit
- .NET 8.0 SDK
- Android SDK (API 24+)

### 2. Installation du SDK .NET

#### Windows
```powershell
# Télécharger et installer depuis
https://dotnet.microsoft.com/download/dotnet/8.0

# Vérifier l'installation
dotnet --version
```

#### macOS
```bash
# Via Homebrew
brew install dotnet-sdk

# Ou télécharger depuis
https://dotnet.microsoft.com/download/dotnet/8.0

# Vérifier l'installation
dotnet --version
```

#### Linux (Ubuntu/Debian)
```bash
# Ajouter le repository Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Installer le SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0

# Vérifier l'installation
dotnet --version
```

### 3. Installation du Workload MAUI

```bash
# Installer le workload .NET MAUI
dotnet workload install maui

# Installer les workloads Android et iOS (sur Mac)
dotnet workload install android
dotnet workload install ios     # macOS uniquement

# Vérifier les workloads installés
dotnet workload list
```

### 4. Configuration de l'Environnement Android

#### Installation d'Android Studio (Recommandé)
1. Télécharger depuis: https://developer.android.com/studio
2. Installer Android Studio
3. Ouvrir Android Studio → SDK Manager
4. Installer:
   - Android SDK Platform 33 (minimum API 24)
   - Android SDK Build-Tools
   - Android Emulator
   - Android SDK Platform-Tools

#### Variables d'Environnement
```bash
# Windows (PowerShell)
$env:ANDROID_HOME = "C:\Users\<USERNAME>\AppData\Local\Android\Sdk"
$env:PATH += ";$env:ANDROID_HOME\platform-tools"

# macOS/Linux
export ANDROID_HOME=$HOME/Library/Android/sdk
export PATH=$PATH:$ANDROID_HOME/platform-tools
```

### 5. Configuration de l'Environnement iOS (macOS uniquement)

```bash
# Installer Xcode depuis l'App Store
# Puis installer les Command Line Tools
xcode-select --install

# Accepter la licence Xcode
sudo xcodebuild -license accept
```

## 🔧 Compilation et Exécution

### 1. Cloner le Projet

```bash
cd "/home/toor/Project/School/mobile app"
cd EcoTrack
```

### 2. Restaurer les Packages NuGet

```bash
dotnet restore
```

### 3. Compiler le Projet

```bash
# Compilation pour Android
dotnet build -f net8.0-android

# Compilation pour iOS (macOS uniquement)
dotnet build -f net8.0-ios

# Compilation Release
dotnet build -c Release -f net8.0-android
```

### 4. Exécuter sur un Émulateur/Appareil

#### Android

**Émulateur:**
```bash
# Lister les émulateurs disponibles
emulator -list-avds

# Démarrer un émulateur
emulator -avd <nom_emulateur> &

# Lancer l'application
dotnet build -t:Run -f net8.0-android
```

**Appareil physique:**
1. Activer le mode développeur sur votre appareil Android
2. Activer le débogage USB
3. Connecter l'appareil via USB
4. Vérifier la détection: `adb devices`
5. Lancer: `dotnet build -t:Run -f net8.0-android`

#### iOS (macOS uniquement)

**Simulateur:**
```bash
# Lister les simulateurs
xcrun simctl list devices

# Lancer l'application sur simulateur
dotnet build -t:Run -f net8.0-ios
```

**Appareil physique:**
1. Connecter l'iPhone/iPad
2. Faire confiance à l'ordinateur
3. Lancer: `dotnet build -t:Run -f net8.0-ios`

### 5. Exécuter depuis Visual Studio

#### Visual Studio 2022 (Windows/Mac)
1. Ouvrir `EcoTrack.csproj`
2. Sélectionner la plateforme cible (Android/iOS)
3. Choisir l'émulateur ou l'appareil
4. Appuyer sur F5 ou cliquer sur le bouton "Run"

#### Visual Studio Code
1. Ouvrir le dossier du projet
2. Installer l'extension "C# Dev Kit"
3. Installer l'extension ".NET MAUI"
4. Ouvrir la palette de commandes (Ctrl+Shift+P)
5. Exécuter: `.NET MAUI: Pick Android Device`
6. Appuyer sur F5

## 📱 Tests de l'Application

### Créer un Compte de Test

1. Lancer l'application
2. Cliquer sur "S'inscrire"
3. Remplir les informations:
   - Nom: Test User
   - Email: test@ecotrack.com
   - Mot de passe: Test123!@#
4. Accepter les conditions
5. Cliquer sur "S'inscrire"

### Tester les Fonctionnalités

#### 1. Ajouter une Activité
- Cliquer sur "+ Ajouter une activité"
- Sélectionner "Transport"
- Choisir "Voiture essence"
- Entrer la distance: 15 km
- Cliquer sur "Enregistrer"

#### 2. Consulter le Tableau de Bord
- Vérifier l'empreinte du jour (devrait être ~3.75 kg CO2)
- Observer les statistiques
- Voir l'activité dans la liste récente

#### 3. Consulter les Badges
- Aller dans l'onglet "Badges"
- Vérifier le badge "Premier Pas" débloqué
- Observer les badges verrouillés

## 🐛 Résolution des Problèmes Courants

### Erreur: Workload MAUI non installé
```bash
dotnet workload install maui
dotnet workload restore
```

### Erreur: Android SDK non trouvé
```bash
# Définir ANDROID_HOME correctement
export ANDROID_HOME=/path/to/android/sdk
export PATH=$PATH:$ANDROID_HOME/platform-tools
```

### Erreur: Base de données corrompue
```bash
# Supprimer le répertoire de données de l'app
# Android: adb shell pm clear com.ecotrack.app
# iOS: Désinstaller l'app du simulateur
```

### Erreur de compilation NuGet
```bash
# Nettoyer et restaurer
dotnet clean
dotnet restore
dotnet build
```

### L'émulateur Android ne démarre pas
```bash
# Vérifier la virtualisation activée dans le BIOS
# Windows: Activer Hyper-V ou HAXM
# Linux: Vérifier KVM

# Créer un nouvel émulateur
# Via Android Studio > AVD Manager
```

## 📊 Base de Données

### Emplacement de la Base de Données

**Android:**
```
/data/data/com.ecotrack.app/files/ecotrack.db3
```

**iOS:**
```
~/Library/Containers/com.ecotrack.app/Data/Documents/ecotrack.db3
```

### Réinitialiser la Base de Données

```bash
# Android
adb shell
run-as com.ecotrack.app
rm files/ecotrack.db3
exit
exit

# iOS Simulator
xcrun simctl get_app_container booted com.ecotrack.app data
# Supprimer le fichier ecotrack.db3 dans le dossier Documents
```

## 🔍 Débogage

### Logs Android
```bash
# Afficher tous les logs
adb logcat

# Filtrer les logs de l'application
adb logcat | grep EcoTrack

# Logs en temps réel avec filtre
adb logcat *:E
```

### Logs iOS
```bash
# Via Xcode
# Ouvrir Xcode > Window > Devices and Simulators
# Sélectionner l'appareil > View Device Logs

# Via console
xcrun simctl spawn booted log stream --predicate 'processImagePath contains "EcoTrack"'
```

## 🚀 Déploiement

### Android (APK)

```bash
# Créer un APK Release
dotnet publish -f net8.0-android -c Release

# L'APK sera dans:
# bin/Release/net8.0-android/publish/
```

### iOS (IPA - nécessite un compte développeur Apple)

```bash
# Créer un IPA
dotnet publish -f net8.0-ios -c Release

# Archive sera dans:
# bin/Release/net8.0-ios/publish/
```

## 📚 Ressources Supplémentaires

- [Documentation .NET MAUI](https://learn.microsoft.com/dotnet/maui/)
- [Documentation Android](https://developer.android.com/)
- [Documentation iOS](https://developer.apple.com/documentation/)
- [Community Toolkit](https://learn.microsoft.com/dotnet/communitytoolkit/)

## 💡 Conseils de Développement

1. **Hot Reload**: Utilisez le Hot Reload pour voir les changements XAML en temps réel
2. **XAML Live Preview**: Activez l'aperçu XAML dans Visual Studio
3. **Debugging**: Utilisez des breakpoints dans les ViewModels pour déboguer la logique
4. **Logs**: Ajoutez des `Debug.WriteLine()` pour tracer l'exécution
5. **Performance**: Utilisez des `CollectionView` au lieu de `ListView` pour de meilleures performances

## 🎯 Checklist de Démarrage

- [ ] SDK .NET 8.0 installé
- [ ] Workload MAUI installé
- [ ] Android SDK configuré (API 24+)
- [ ] Émulateur Android créé et fonctionnel
- [ ] Projet cloné et packages restaurés
- [ ] Compilation réussie
- [ ] Application lancée sur émulateur
- [ ] Compte de test créé
- [ ] Première activité enregistrée
- [ ] Dashboard et badges consultés

Si tous les points sont cochés, vous êtes prêt à développer avec EcoTrack ! 🎉
