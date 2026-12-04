// <copyright file="LocaleFR.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// Purpose: French text for Parking Control's Options UI.

namespace ParkingControl
{
    using System.Collections.Generic;
    using Colossal;

    /// <summary>
    /// French localization entries for <see cref="PCSettings"/>.
    /// </summary>
    public sealed class LocaleFR : IDictionarySource
    {
        private readonly PCSettings m_Settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocaleFR"/> class.
        /// </summary>
        /// <param name="settings">Options settings whose localization IDs are used.</param>
        public LocaleFR(PCSettings settings)
        {
            m_Settings = settings;
        }

        /// <inheritdoc/>
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Options tabs and groups.
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },
                { m_Settings.GetOptionTabLocaleID(PCSettings.kActionsTab), "Actions" },
                { m_Settings.GetOptionTabLocaleID(PCSettings.kAboutTab), "À propos" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kStreetParkingGroup), "Stationnement sur rue" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kRoadSizeGroup), "Ville entière par taille de route" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kStatusGroup), "État des véhicules personnels" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutInfoGroup), "Informations sur le mod" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutLinksGroup), "Liens" },
                { m_Settings.GetOptionGroupLocaleID(PCSettings.kAboutDebugGroup), "Diagnostic" },

                // Street-parking controls.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.Scope)), "Stationnement sur rue interdit" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.Scope)),
                    "Choisissez :\n" +
                    "Recommandé : <1. Par quartier> - affiche dans le jeu la politique de quartier **[Interdiction de stationner en bord de route]**.\n" +
                    "<2. Manuel uniquement> - les interdictions ville/quartiers sont désactivées. Le bouton manuel [Interdiction de stationner] fonctionne avec n’importe quel choix.\n" +
                    "<3. Ville entière> - interdit le stationnement sur rue dans toute la ville. Les routes avec places peintes en épi ou en bataille sont exclues.\n" +
                    "- Les voies sont désactivées pour empêcher de nouveaux stationnements sur rue.\n" +
                    "- Les voitures déjà garées se déplacent progressivement après l’interdiction ; les grandes zones prennent plus de temps.\n" +
                    "- Les parkings payants et le stationnement normal des bâtiments restent disponibles.\n" +
                    "**Certaines routes excluent déjà le stationnement sur rue, comme les autoroutes, les petites ruelles à double sens et les routes asymétriques à 3 voies.**"
                },

                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.ByDistrict), "1. Par quartier" },
                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.Off), "2. Manuel uniquement" },
                { m_Settings.GetEnumValueLocaleID(PCSettings.ParkingScope.WholeCity), "3. Ville entière" },

                // Citywide road-size bans.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.BanFourLaneRoads)), "Interdire le stationnement sur routes à 4 voies" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.BanFourLaneRoads)),
                    "Interdit le stationnement sur la plupart des <routes à 4 voies> dans toute la ville.\n" +
                    "- Fonctionne aussi avec les routes personnalisées de Road Builder (RB) ayant 4 voies de circulation.\n" +
                    "- Exception : les routes avec places peintes, comme le stationnement en épi ou en bataille, ne sont pas touchées.\n" +
                    "- S’ajoute au menu ci-dessus et aux routes <Interdiction de stationner> manuelles ; n’annule jamais une autre interdiction.\n" +
                    "**Les routes sans stationnement, comme les autoroutes, ne sont pas concernées.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.BanSixLaneRoads)), "Interdire le stationnement sur routes à 6 voies" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.BanSixLaneRoads)),
                    "Interdit le stationnement sur la plupart des <routes à 6 voies> dans toute la ville.\n" +
                    "- Fonctionne aussi avec les routes personnalisées de Road Builder (RB) ayant 6 voies de circulation.\n" +
                    "- Exception : les routes avec places peintes, comme le stationnement en épi ou en bataille, ne sont pas touchées.\n" +
                    "- S’ajoute au menu ci-dessus et aux routes <Interdiction de stationner> manuelles ; n’annule jamais une autre interdiction.\n" +
                    "**Les routes sans stationnement, comme les autoroutes, ne sont pas concernées.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShowInstructions)), "Afficher les instructions" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShowInstructions)),
                    "Explique comment utiliser le mode <Par quartier>."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShowStatus)), "Afficher l’état" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShowStatus)),
                    "<Affiche ci-dessous les totaux actuels de stationnement.>\n" +
                    "Le statut n’est collecté que lorsque le menu Options est ouvert ;\n" +
                    "aucun scan en arrière-plan ne tourne pendant la partie."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.DistrictInstructions)),
                    "<Mode par quartier>\n" +
                    "1. Choisissez <Par quartier> ci-dessus.\n" +
                    "2. Créez/sélectionnez un quartier.\n" +
                    "3. Ouvrez <Politiques> et activez **Interdiction de stationner en bord de route [✓]**.\n" +
                    "4. L’interdiction et le tarif peuvent être actifs ensemble. Le tarif s’applique aux voitures encore présentes ou qui réussissent à se garer.\n" +
                    "Les routes hors des quartiers interdits gardent le stationnement normal."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.DistrictInstructions)), string.Empty },

                // In-city Roads Services tool.
                { $"Assets.NAME[{ManualNoParkingToolSystem.kToolId}]", "Interdiction de stationner" },
                { $"Assets.DESCRIPTION[{ManualNoParkingToolSystem.kToolId}]", "Ajoutez ou retirez des interdictions manuelles de stationner en bord de route.\n\nLe clic droit retire uniquement l’interdiction manuelle. Les interdictions du quartier et de la ville restent actives.\n\nGlissez sur plusieurs côtés de route pour les modifier." },

                // In-city district policy.
                { $"Policy.TITLE[{ParkingPolicySystem.kPrefabName}]", "Interdiction de stationner en bord de route" },
                { $"Policy.DESCRIPTION[{ParkingPolicySystem.kPrefabName}]",
                    "Empêche les voitures et motos de stationner en bord de route dans ce quartier.\n" +
                    "- Les voitures déjà garées se déplacent progressivement ; les grandes zones prennent plus de temps."
                },

                // Native mouse action hints for the No Parking road tool.
                { $"Common.ACTION[{ManualNoParkingTooltipSystem.kUpgradeHintId}]", "Ajouter" },
                { $"Common.ACTION[{ManualNoParkingTooltipSystem.kDowngradeHintId}]", "Retirer" },

                // Live Options status rows, in display order.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.EnforcementStatus)), "Parking sur rue" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.EnforcementStatus)),
                    "Affiche uniquement la portée choisie <Ville entière> ou <Par quartier>. Les interdictions manuelles sont séparées.\n" +
                    "Les interdictions des routes à 4 et 6 voies sont également comptées ici.\n" +
                    "<Manuel uniquement> = interdictions ville/quartiers coupées ; les routes <Interdiction de stationner> manuelles restent actives.\n" +
                    "<Garées> = voitures encore garées dans la portée choisie.\n" +
                    "<Fermées> = sections de voie en bordure fermées / sections ciblées.\n" +
                    "<Quartiers> = quartiers avec interdiction / total des quartiers.\n" +
                    "<VÉRIF.> = certaines sections ciblées ne correspondent pas encore à l’interdiction choisie.\n" +
                    "<---------------------->\n" +
                    "**Si [VÉRIF.] apparaît après une modification ou reconstruction de route, faites tourner la ville un moment puis rouvrez Options > État. Si cela reste, utilisez À propos > Diagnostic > Écrire rapport.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ManualStatus)), "Interdiction manuelle" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ManualStatus)),
                    "Affiche uniquement les routes réglées avec l’outil manuel <Interdiction de stationner>.\n" +
                    "<Garées> = voitures encore garées sur ces routes interdites manuellement.\n" +
                    "<Fermées> = sections de voie en bordure fermées / ciblées manuellement.\n" +
                    "Les interdictions manuelles peuvent chevaucher Ville entière ou quartiers ; ne pas ajouter cette ligne aux totaux <Parking sur rue>.\n" +
                    "**Si [VÉRIF.] apparaît après avoir fait tourner la ville un moment, utilisez À propos > Diagnostic > Écrire rapport et joignez-le à votre demande d’aide.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ShareStatus)), "Usage du parking" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ShareStatus)),
                    "Affiche l’utilisation du stationnement dans <toute la ville>. Ne suit pas la portée de l’interdiction Ville entière / par quartier.\n" +
                    "<Public> = places occupées / totales dans les parkings publics.\n" +
                    "Utilise les mêmes données que le panneau Stationnement des Routes de CS2.\n" +
                    "<Rue> = voitures garées sur les routes. Ville entière laisse les places peintes disponibles, donc ces voitures restent comptées ici.\n" +
                    "<Bât.> = voitures garées dans les bâtiments ou garages.\n" +
                    "<Total> = voitures garées connues en ville (public + rue + bâtiment).\n" +
                    "**Les connexions extérieures et les zones d’attente inconnues sont exclues.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.SupplyStatus)), "Évaluation du parking" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.SupplyStatus)),
                    "Indique le taux de remplissage des <parkings de la ville>.\n" +
                    "<Stationnés> = places occupées / totales, les mêmes chiffres que l'InfoView stationnement du jeu.\n" +
                    "Le pourcentage indique combien de ces places restent libres.\n" +
                    "<POOR> = moins de 15% de libre.\n" +
                    "<OK> = de 15% à moins de 30% de libre.\n" +
                    "<GOOD> = 30% ou plus de libre.\n" +
                    "**Il s'agit de voitures garées dans des parkings, pas dans la rue.**"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VehicleStatus)), "Position autos" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.VehicleStatus)),
                    "Cette ligne affiche les données de toute la ville, pas seulement des quartiers interdits.\n" +
                    "<Rue> = stationnées sur les voies publiques.\n" +
                    "<Visibles> = voitures visibles et cliquables dans les parkings ouverts ou les places extérieures des bâtiments.\n" +
                    "<Intérieur> = dans les bâtiments ou garages.\n" +
                    "<OC> = stockage de connexion extérieure à la limite de la ville ; certaines voitures de ménages entrants commencent là (zone d’attente).\n" +
                    "Les voitures sans voie de stationnement attribuée sont omises ici et visibles seulement dans le rapport du journal (onglet À propos)."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.UpdatedStatus)), "Mis à jour" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.UpdatedStatus)), "Heure de la dernière actualisation de ces valeurs à l’échelle de la ville." },

                // About tab.
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.NameText)), "Nom du mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VersionText)), "Version" },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.OpenParadox)), "Lien Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.OpenParadox)), "Ouvre la page de l’auteur sur Paradox Mods." },
                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.ReportToLog)), "Écrire rapport" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.ReportToLog)),
                    "Écrit les détails du stationnement sur rue et les données associées dans \n" +
                    "<Logs/ParkingControl.log>.\n" +
                    "Si besoin, écrivez un 2e rapport plus tard dans la même ville chargée.\n" +
                    "- Compare jusqu’à 20 ID d’entité échantillonnés de différentes catégories.\n" +
                    "- Indique si chaque échantillon est resté, a roulé, s’est garé ailleurs ou a disparu.\n" +
                    "- Scene Explorer est nécessaire pour suivre les ID d’entité dans la ville."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.OpenLog)), "Ouvrir le journal" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.OpenLog)), "Ouvre <Logs/ParkingControl.log>, ou le dossier Logs si le fichier n’existe pas encore." },

                { m_Settings.GetOptionLabelLocaleID(nameof(PCSettings.VerboseLog)), "Journal détaillé" },
                { m_Settings.GetOptionDescLocaleID(nameof(PCSettings.VerboseLog)),
                    "Détails DEBUG automatiques.\n" +
                    "Pas pour une partie normale ; désactivez-le hors diagnostic.\n" +
                    "Écrire rapport fonctionne même désactivé."
                },

                // Dynamic values used by the live status rows.
                { ParkingStatusLocale.kLoadCity, "Aucune ville chargée." },
                { ParkingStatusLocale.kCollecting, "Collecte de l’état du stationnement..." },
                { ParkingStatusLocale.kUnavailable, "L’état du stationnement n’est pas disponible." },
                { ParkingStatusLocale.kCollectionFailed, "Impossible de collecter l’état du stationnement ; consultez ParkingControl.log." },
                { ParkingStatusLocale.kCompactEnforcementFormat, "{0} garées | {1}/{2} fermées{3}" },
                { ParkingStatusLocale.kManualEnforcementFormat, "{0} garées | {1}/{2} voies fermées{3}" },
                { ParkingStatusLocale.kDistrictEnforcementFormat, "{0} garées | {1}/{2} fermées | {3}/{4} quartiers{5}" },
                { ParkingStatusLocale.kVehicleFormat, "{0} rue | {1} visibles | {2} intérieur | {3} OC" },
                { ParkingStatusLocale.kSupplyFormat, "{0} = {1} | Stationnés {2}/{3}" },
                { ParkingStatusLocale.kShareFormat, "{0} public | {2} rue | {1} bât. | {3} total" },
                { ParkingStatusLocale.kStatusOk, "OK" },
                { ParkingStatusLocale.kStatusOff, "Manuel uniquement = interdictions ville/quartiers coupées | routes manuelles actives" },
                { ParkingStatusLocale.kManualNone, "Aucune" },
                { ParkingStatusLocale.kStatusCheck, "VÉRIF." },
                { ParkingStatusLocale.kRatingPoor, "MAUVAIS" },
                { ParkingStatusLocale.kRatingGood, "BON" },
                { ParkingStatusLocale.kRatingNA, "N/D" },
            };
        }

        /// <inheritdoc/>
        public void Unload()
        {
        }
    }
}
