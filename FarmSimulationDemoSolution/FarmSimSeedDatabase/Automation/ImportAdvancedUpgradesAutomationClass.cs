namespace FarmSimSeedDatabase.Automation;
public static class ImportAdvancedUpgradesAutomationClass
{
    public static async Task ImportUpgradesAsync()
    {
        BasicList<AdvancedUpgradeAutomationPlanDocument> list = [];
        IDocumentImporter<AdvancedUpgradeAutomationPlanDocument> db = new AdvancedUpgradeAutomationPlanDatabase();
        AdvancedUpgradeAutomationPlanDocument document = new()
        {
            Tracks = GetCountryUpgrades(),
            Theme = BuiltInThemesClass.Country
        };
        list.Add(document);
        document = new()
        {
            Tracks = GetTropicalUpgrades(),
            Theme = BuiltInThemesClass.Tropical
        };
        list.Add(document);
        await db.ImportAsync(list);
    }

    private static AdvancedUpgradeAutomationTrack GetFastQueTrack()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.QueueSize,
            MaxLevel = 5,
            Ladder = new()
            {
                ValueByLevel =
                [
                    50, 55, 60, 65, 70 //can reduce the numbers if necessary.
                ],
                CostByLevel =
                [
                    100, 150, 200, 300, 500
                ]
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetFastTimeReduction(bool apples = false)
    {
        AdvancedUpgradeAutomationTrack output;
        if (apples == false)
        {
            output = new()
            {
                Effect = EnumAdvancedUpgradeAutomationEffect.ReducedTimePercent,
                MaxLevel = 3,
                Ladder = new()
                {
                    ValueByLevel =
                    [
                        20, 60, 90
                    ],
                        CostByLevel =
                    [
                        200, 400, 800
                    ]
                }
            };
        }
        else
        {
            output = new()
            {
                Effect = EnumAdvancedUpgradeAutomationEffect.ReducedTimePercent,
                MaxLevel = 2,
                Ladder = new()
                {
                    ValueByLevel =
                    [
                        40, 85
                    ],
                        CostByLevel =
                    [
                        400, 1100
                    ]
                }
            };
        } 
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetBuildingTimeReduction()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.ReducedTimePercent,
            MaxLevel = 10,
            Ladder = new()
            {
                ValueByLevel =
                [
                    6, 12, 18, 24, 30, 36, 42, 48, 54, 60
                ],
                CostByLevel = [
                    250, 500,
                    900, 1500,
                    2400, 3600,
                    5200,
                    9000, 15000, 25000
                ]
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetStandardTimeReduction()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.ReducedTimePercent,
            MaxLevel = 5,
            Ladder = new()
            {
                ValueByLevel =
                [
                    15, 25, 35, 45, 60
                ],
                CostByLevel = [150, 300, 600, 1200, 3600, 12000]
               
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetFlexibleQue(int increaseBy)
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.QueueSize,
            IsUnlimited = true,
            Ladder = new()
            {
                ValueByLevel =
            [
                increaseBy, increaseBy, increaseBy, increaseBy,
                increaseBy, increaseBy, increaseBy, increaseBy
            ],
                CostByLevel =
            [
                40, 50, 80, 100,
                300, 500, 1000, 2500
            ],
                CostPerLevelAfterMax = 4000,
                ValuePerLevelAfterMax = increaseBy
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetVirtualWorkshopCountTracks()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 5,
            Ladder = new()
            {
                ValueByLevel =
                [
                    1, 1, 1, 1, 1
                ],
                CostByLevel = [400, 900, 2400, 6000, 15000]
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetVirtualCropTreeCountTracks()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 4,
            Ladder = new()
            {
                ValueByLevel =
                [
                    1, 1, 1, 1
                ],
                CostByLevel = [120, 300, 750, 1800]
            }
        };
        return output;
    }
    private static AdvancedUpgradeAutomationTrack GetVirtualAnimalCountTracks()
    {
        AdvancedUpgradeAutomationTrack output = new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 2,
            Ladder = new()
            {
                
                ValueByLevel =
                [
                    1, 1
                ],
                CostByLevel =
                [
                    600, 2000
                ],
            }
        };
        return output;
    }
    private static BasicList<AdvancedUpgradeAutomationPlanModel> GetCountryUpgrades()
    {
        BasicList<AdvancedUpgradeAutomationPlanModel> output = [];
        AdvancedUpgradeAutomationPlanModel item = new()
        {
            Target = CountryItemList.Wheat
        };
        item.Tracks.Add(GetFastQueTrack());
        //fast items has no virtual count requirements
        item.Tracks.Add(GetFastTimeReduction());
        item.Tracks.Add(new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 1,
            Ladder = new()
            {
                CostByLevel = [400], //decided to make this a little more expensive than others (since this will allow me eventually to get the instant unlimited).
                ValueByLevel = [1]
            }
        });
        output.Add(item);
        item = new()
        {
            Target = CountryItemList.Milk //must be milk so it can convert to instant unlimited
        };
        item.Tracks.Add(GetFastQueTrack());
        //fast items has no virtual count requirements
        item.Tracks.Add(GetFastTimeReduction());
        //actually decided to require at least a second cow first.
        item.Tracks.Add(new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 1,
            Ladder = new()
            {
                CostByLevel = [1200], //i wanted to make the cow more expensive (since you only need the second one before you can do the unlimited in addition to the other requirements
                ValueByLevel = [1]
            }
        });
        output.Add(item);
        item = new()
        {
            Target = CountryItemList.Apple //must be the item for the trees.
        };

        item.Tracks.Add(GetFastQueTrack());



        //fast items has no virtual count requirements
        item.Tracks.Add(GetFastTimeReduction(true));
        output.Add(item);
        Dictionary<string, int> basics = new()
        {
            [CountryItemList.Corn] = 24,
            [CountryItemList.Carrot] = 24,
            [CountryItemList.Strawberry] = 6,
            [CountryItemList.Tomato] = 12,
            [CountryItemList.HoneyComb] = 6,
            [CountryItemList.Peach] = 2,
        };
        foreach (var temp in basics)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            item.Tracks.Add(GetVirtualCropTreeCountTracks());
            item.Tracks.Add(GetStandardTimeReduction());
            output.Add(item);
        }
        Dictionary<string, int> animals = new()
        {
            [CountryItemList.Eggs] = 20,
            [CountryItemList.GoatMilk] = 24,
            [CountryItemList.Wool] = 6
        };

        foreach (var temp in animals)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            item.Tracks.Add(GetVirtualAnimalCountTracks());
            item.Tracks.Add(GetStandardTimeReduction());
            output.Add(item);
        }

        Dictionary<string, int> worksites = new()
        {
            [CountryWorksiteListClass.GrandmasGlade] = 4,
            [CountryWorksiteListClass.Pond] = 1,
            [CountryWorksiteListClass.Mines] = 2
        };
        foreach (var temp in worksites)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            output.Add(item);
        }
        BasicList<string> smallest =
           [
               CountryItemList.CarrotCake,
                CountryItemList.StrawberryShortCake,
                CountryItemList.Socks,
                CountryItemList.Trousers,
                CountryItemList.Blanket
           ];
        Dictionary<string, int> craftings = new()
        {
            [CountryItemList.Flour] = 40,
            [CountryItemList.Sugar] = 20,
            [CountryItemList.Biscuit] = 15,
            [CountryItemList.ApplePie] = 15,
            [CountryItemList.PeachYogurt] = 20
        };
        foreach (var temp in smallest)
        {
            craftings.Add(temp, 2);
        }
        BasicList<string> average =
            [
                CountryItemList.BlackberryTart,
                CountryItemList.Butter,
                CountryItemList.HerbButter,
                CountryItemList.FarmersSoup,
                CountryItemList.GranolaBar
            ];
        foreach (var temp in average)
        {
            craftings.Add(temp, 10);
        }
        foreach(var temp in craftings)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            output.Add(item);
        }
        BasicList<string> buildings =
            [
                CountryWorkshopList.Windmill,
                CountryWorkshopList.PastryOven,
                CountryWorkshopList.Dairy,
                CountryWorkshopList.StovetopOven,
                CountryWorkshopList.Loom
            ];
        foreach(var building in buildings)
        {
            item = new()
            {
                Target = building
            };
            item.Tracks.Add(GetVirtualWorkshopCountTracks());
            item.Tracks.Add(GetBuildingTimeReduction());
            output.Add(item);
        }

        return output;
    }
    private static BasicList<AdvancedUpgradeAutomationPlanModel> GetTropicalUpgrades()
    {
        BasicList<AdvancedUpgradeAutomationPlanModel> output = [];
        AdvancedUpgradeAutomationPlanModel item = new()
        {
            Target = TropicalItemList.Pineapple
        };
        item.Tracks.Add(GetFastQueTrack());
        item.Tracks.Add(new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 1,
            Ladder = new()
            {
                CostByLevel = [400], //decided to make this a little more expensive than others (since this will allow me eventually to get the instant unlimited).
                ValueByLevel = [1]
            }
        });


        item.Tracks.Add(GetFastTimeReduction());
        output.Add(item);
        item = new()
        {
            Target = TropicalItemList.Fish
        };
        item.Tracks.Add(GetFastQueTrack());
        item.Tracks.Add(new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 1,
            Ladder = new()
            {
                CostByLevel = [1200], //i wanted to make the cow more expensive (since you only need the second one before you can do the unlimited in addition to the other requirements
                ValueByLevel = [1]
            }
        });
        //fast items has no virtual count requirements
        item.Tracks.Add(GetFastTimeReduction());
        output.Add(item);
        item = new()
        {
            Target = TropicalItemList.Coconut
        };

        item.Tracks.Add(new()
        {
            Effect = EnumAdvancedUpgradeAutomationEffect.VirtualCount,
            MaxLevel = 1,
            Ladder = new()
            {
                CostByLevel = [600], //decided to make this a little more expensive than others (since this will allow me eventually to get the instant unlimited).
                ValueByLevel = [1]
            }
        });

        item.Tracks.Add(GetFastQueTrack());
        item.Tracks.Add(GetFastTimeReduction());

        output.Add(item);


        Dictionary<string, int> basics = new()
        {
            [TropicalItemList.Rice] = 60,
            [TropicalItemList.Orchid] = 18,
            [TropicalItemList.SugarCane] = 12,
            [TropicalItemList.Tapioca] = 9,
            [TropicalItemList.Mango] = 12,
            [TropicalItemList.Lime] = 3,
        };
        foreach (var temp in basics)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            item.Tracks.Add(GetVirtualCropTreeCountTracks());
            item.Tracks.Add(GetStandardTimeReduction());
            output.Add(item);
        }
        Dictionary<string, int> animals = new()
        {
            [TropicalItemList.Egg] = 10,
            [TropicalItemList.Mushroom] = 8,
        };
        foreach (var temp in animals)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            item.Tracks.Add(GetVirtualAnimalCountTracks());
            item.Tracks.Add(GetStandardTimeReduction());
            output.Add(item);
        }
        Dictionary<string, int> worksites = new()
        {
            [TropicalWorksiteListClass.CorelReef] = 4,
            [TropicalWorksiteListClass.HotSprings] = 2,
            [TropicalWorksiteListClass.SmugglersCave] = 3
        };
        foreach (var temp in worksites)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            output.Add(item);
        }


        BasicList<string> smallest =
           [
               TropicalItemList.MangoJuice,
               TropicalItemList.CrabBites,
               TropicalItemList.ScentedSoap,
               TropicalItemList.TruffleFries,
               TropicalItemList.Ceviche
           ];
        Dictionary<string, int> craftings = new()
        {
            [TropicalItemList.SteamedRice] = 40,
            [TropicalItemList.PineappleSmoothie] = 20,
            [TropicalItemList.PinaColada] = 15,
            [TropicalItemList.FishRoll] = 15,
            [TropicalItemList.CrabRoll] = 15,
            [TropicalItemList.GrilledCrab] = 20,
            [TropicalItemList.SearedFish] = 20,
            [TropicalItemList.Sugar] = 20
        };
        foreach (var temp in smallest)
        {
            craftings.Add(temp, 2);
        }
        BasicList<string> average =
            [
                TropicalItemList.CoconutOil,
                TropicalItemList.EggRoll,
                TropicalItemList.FriedRice,
                TropicalItemList.OrchidPerfume
            ];
        foreach (var temp in average)
        {
            craftings.Add(temp, 10);
        }
        foreach (var temp in craftings)
        {
            item = new()
            {
                Target = temp.Key
            };
            item.Tracks.Add(GetFlexibleQue(temp.Value));
            output.Add(item);
        }
        BasicList<string> buildings =
            [
                TropicalWorkshopList.HuluHit,
                TropicalWorkshopList.SushiStand,
                TropicalWorkshopList.Grill,
                TropicalWorkshopList.ArtisanWorkshop,
                TropicalWorkshopList.BeachfrontKitchen,
                TropicalWorkshopList.Mill
            ];
        foreach (var building in buildings)
        {
            item = new()
            {
                Target = building
            };
            item.Tracks.Add(GetVirtualWorkshopCountTracks());
            item.Tracks.Add(GetBuildingTimeReduction());
            output.Add(item);
        }

        return output;

    }
}
