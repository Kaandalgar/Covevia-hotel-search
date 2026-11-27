using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace RotaAtlasi.Services;

internal static class BookingScreenshotData
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static T? Read<T>(string path) where T : class
    {
        var separator = path.IndexOf('?');
        var endpoint = separator < 0 ? path : path[..separator];
        var query = QueryHelpers.ParseQuery(separator < 0 ? "" : path[separator..]);
        var json = endpoint switch
        {
            "searchDestination" => string.Equals(query["query"].ToString(), "Antalya", StringComparison.OrdinalIgnoreCase)
                ? DestinationJson : EmptyDestinationJson,
            "searchHotels" when query["dest_id"].ToString() == "-735347" => ResultsJson,
            "getHotelDetails" when query["hotel_id"].ToString() == "13309" => DetailsJson,
            _ => throw new HttpRequestException("Bu otel için demo kaydı bulunamadı.", null, HttpStatusCode.NotFound)
        };

        return JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    private const string EmptyDestinationJson = """{"status":true,"data":[]}""";

    private const string DestinationJson = """
    {
      "status": true,
      "data": [
        {
          "name": "Antalya",
          "dest_id": "-735347",
          "search_type": "city",
          "cc1": "tr",
          "label": "Antalya, Türkiye"
        }
      ]
    }
    """;

    private const string ResultsJson = """
    {
      "status": true,
      "data": {
        "hotels": [
          {
            "hotel_id": 13309,
            "property": {
              "name": "Porto Bello Hotel Resort & Spa",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/231324425.jpg?k=2fe96a17d9dc679170217329d1754f32992082f97f6391c5aae26fb39ae64129&o="
              ],
              "reviewScore": 9.2,
              "reviewCount": 4595,
              "propertyClass": 5,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 25,479",
                  "currency": "TRY",
                  "value": 25479.384305264786
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 3046.4230125197737
                }
              }
            }
          },
          {
            "hotel_id": 12872266,
            "property": {
              "name": "PRUVA İNN HoTEL",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/603856799.jpg?k=763b0a035a77c5f72623e3a3528d88eacdba03df22ab2b2741a393a1a90af693&o="
              ],
              "reviewScore": 8.9,
              "reviewCount": 918,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 4,321",
                  "currency": "TRY",
                  "value": 4321.485853985051
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 475.36212066994887
                }
              }
            }
          },
          {
            "hotel_id": 10484551,
            "property": {
              "name": "C Suites Antalia Airport",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/481035122.jpg?k=6afc0340cf865d6b28d3512a5aa5865a59b0cb1c4c3ffe7c008fc86f4d2417c8&o="
              ],
              "reviewScore": 8,
              "reviewCount": 1903,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 6,287",
                  "currency": "TRY",
                  "value": 6287.013609264202
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 691.5731511045709
                }
              }
            }
          },
          {
            "hotel_id": 186675,
            "property": {
              "name": "Behram Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/576045827.jpg?k=ec2d16b13fcb89cca01dd0a40d8be1e351dd9dc9df3f890346e454953dc0197e&o="
              ],
              "reviewScore": 7.9,
              "reviewCount": 499,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 6,080",
                  "currency": "TRY",
                  "value": 6079.883508271256
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 668.7853664157788
                }
              }
            }
          },
          {
            "hotel_id": 16965556,
            "property": {
              "name": "Looks Prive Suites",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/912322797.jpg?k=5d055c91d99c00b4eb2916488275bb4604d290da117a0ede136479d8f8d6fe87&o="
              ],
              "reviewScore": 9,
              "reviewCount": 88,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 7,040",
                  "currency": "TRY",
                  "value": 7039.887169313847
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 703.9898196550572
                }
              }
            }
          },
          {
            "hotel_id": 235209,
            "property": {
              "name": "Club Hotel Sera",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/783372700.jpg?k=570c418440844836054179746403c0872067e40df7ce49a4d6496b9d3fc43099&o="
              ],
              "reviewScore": 8.8,
              "reviewCount": 901,
              "propertyClass": 5,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 17,546",
                  "currency": "TRY",
                  "value": 17545.541109262824
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 2097.8270278674813
                }
              }
            }
          },
          {
            "hotel_id": 17678066,
            "property": {
              "name": "Ankara Pansiyon",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/939723201.jpg?k=8af95aabe29cc75c5864a8927d0041c235ad6534df2e127550c4b447d4da3853&o="
              ],
              "reviewScore": 0,
              "reviewCount": 0,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 5,413",
                  "currency": "TRY",
                  "value": 5413.369752620485
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 541.3380779857209
                }
              }
            }
          },
          {
            "hotel_id": 49831,
            "property": {
              "name": "Sealife Family Resort Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/793222356.jpg?k=306181b4ca836fd035cb87f35dedbbb058ab164b8982207f4bee7360e4f7b97c&o="
              ],
              "reviewScore": 9.3,
              "reviewCount": 5914,
              "propertyClass": 5,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 18,473",
                  "currency": "TRY",
                  "value": 18473.389348020144
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 2208.744488449245
                }
              }
            }
          },
          {
            "hotel_id": 8309240,
            "property": {
              "name": "PEARLY HOTEL",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/366904837.jpg?k=a07bf1a1670451519ac2b7ae3a21ec04529317aae9ede798bb6118cdae4569e8&o="
              ],
              "reviewScore": 8.1,
              "reviewCount": 1284,
              "propertyClass": 3,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 8,310",
                  "currency": "TRY",
                  "value": 8309.56320563977
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 993.5650560100925
                }
              }
            }
          },
          {
            "hotel_id": 12140668,
            "property": {
              "name": "Lucky Monkey Midi Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/630576650.jpg?k=135b9e5dbd33d05a0e100de3441a5881b37d8654c5f748e58d1e599a9ad97a67&o="
              ],
              "reviewScore": 8.6,
              "reviewCount": 106,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 8,941",
                  "currency": "TRY",
                  "value": 8941.004834891943
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 983.508216118402
                }
              }
            }
          },
          {
            "hotel_id": 11651220,
            "property": {
              "name": "Laristone Suite Spa Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/900859351.jpg?k=34112f82c1adecc46aa6b4c887767b09098972f6bfe8097d353692a1c17d61ca&o="
              ],
              "reviewScore": 8.1,
              "reviewCount": 356,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 7,712",
                  "currency": "TRY",
                  "value": 7711.616807934759
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 848.2812121800242
                }
              }
            }
          },
          {
            "hotel_id": 2462129,
            "property": {
              "name": "Loft 1502 Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/474977246.jpg?k=0fa5bb1b0575982ad80e1697a88d04b2cb96c18b36efafd2d712285b37cac71e&o="
              ],
              "reviewScore": 7.5,
              "reviewCount": 171,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 7,294",
                  "currency": "TRY",
                  "value": 7293.623886318012
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 872.0449073188322
                }
              }
            }
          },
          {
            "hotel_id": 8634362,
            "property": {
              "name": "Qinn Hotels",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/541154609.jpg?k=8eeccd66d86e7a6585350cd56a3d79eb21451fd3fa22495e7920798bb559f3db&o="
              ],
              "reviewScore": 7.6,
              "reviewCount": 487,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 5,900",
                  "currency": "TRY",
                  "value": 5899.919004946268
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 705.3957923372836
                }
              }
            }
          },
          {
            "hotel_id": 244174,
            "property": {
              "name": "Megasaray Westbeach Antalya",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/793061246.jpg?k=913f920c7cbf586f846c2fec4e3e74c49da96de6f708161995f192ba69e774e2&o="
              ],
              "reviewScore": 9,
              "reviewCount": 3906,
              "propertyClass": 5,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 16,324",
                  "currency": "TRY",
                  "value": 16324.21399235041
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 1951.776791085141
                }
              }
            }
          },
          {
            "hotel_id": 284977,
            "property": {
              "name": "Adonis Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/81811462.jpg?k=cd76669d42bd862bc1dd86868ef54049a768e41bf917542230a6dc316169b8de&o="
              ],
              "reviewScore": 7.8,
              "reviewCount": 1261,
              "propertyClass": 4,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 8,950",
                  "currency": "TRY",
                  "value": 8949.837651507341
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 1070.0609971599351
                }
              }
            }
          },
          {
            "hotel_id": 17548224,
            "property": {
              "name": "Loewinn Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/933444154.jpg?k=fc3c95c15682240c5655ddacf2d28fca81bae0227e32e89d6c63eb17a129917e&o="
              ],
              "reviewScore": 10,
              "reviewCount": 11,
              "propertyClass": 3,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 5,684",
                  "currency": "TRY",
                  "value": 5684.038791613346
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 568.404430523171
                }
              }
            }
          },
          {
            "hotel_id": 17621528,
            "property": {
              "name": "Verde Mare Suites Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/937805562.jpg?k=0d2eccaa6fe4bca1a1a7f5efdd82b3c41c3784a70c45a022b5ae21e617aa81c0&o="
              ],
              "reviewScore": 10,
              "reviewCount": 3,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 6,544",
                  "currency": "TRY",
                  "value": 6544.163256034242
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 654.4168769652605
                }
              }
            }
          },
          {
            "hotel_id": 11505831,
            "property": {
              "name": "Toprak City Hotel Antalya",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/567489860.jpg?k=af0caf8916cd9e24e4390d53964b06947633ca675f0eef85706ee19986d8fda5&o="
              ],
              "reviewScore": 8.7,
              "reviewCount": 563,
              "propertyClass": 0,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 6,954",
                  "currency": "TRY",
                  "value": 6954.111808461309
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 764.9538978800691
                }
              }
            }
          },
          {
            "hotel_id": 296145,
            "property": {
              "name": "The Corner Park Hotel",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/916803257.jpg?k=4c8b8f812fc04a45e8f377d5ba65494091ef9145daf3ad808eedbfdec4745898&o="
              ],
              "reviewScore": 8.8,
              "reviewCount": 95,
              "propertyClass": 3,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 12,577",
                  "currency": "TRY",
                  "value": 12576.894300076474
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 1503.7897855808956
                }
              }
            }
          },
          {
            "hotel_id": 4451225,
            "property": {
              "name": "AY OTEL 2",
              "photoUrls": [
                "https://cf.bstatic.com/xdata/images/hotel/square500/175428339.jpg?k=2b7e38ca7d48632b5036b3911b3029780e8e457a60a2e513f53fd3a8a31b86c1&o="
              ],
              "reviewScore": 8.1,
              "reviewCount": 1037,
              "propertyClass": 2,
              "priceBreakdown": {
                "grossPrice": {
                  "amountRounded": "TL 4,644",
                  "currency": "TRY",
                  "value": 4644.352318007864
                },
                "excludedPrice": {
                  "currency": "TRY",
                  "value": 510.8808501558426
                }
              }
            }
          }
        ]
      }
    }
    """;

    private const string DetailsJson = """
    {
      "status": true,
      "data": {
        "hotel_id": 13309,
        "hotel_name": "Porto Bello Hotel Resort & Spa",
        "url": "https://www.booking.com/hotel/tr/porto-bello-resort-spa.html",
        "city": "Antalya",
        "address": "Liman Mah.1. Sok. Konyaalti",
        "district": "Konyaaltı Plajı",
        "latitude": 36.851835695441,
        "longitude": 30.6225496530533,
        "review_nr": 4595,
        "facilities_block": {
          "facilities": [
            {
              "name": "3 yüzme havuzu",
              "icon": "pool"
            },
            {
              "icon": "spa",
              "name": "Spa ve sağlıklı yaşam merkezi"
            },
            {
              "name": "Denize sıfır",
              "icon": "beach"
            },
            {
              "name": "Sigara içilmeyen odalar",
              "icon": "nosmoking"
            },
            {
              "name": "Fitness merkezi",
              "icon": "fitness"
            },
            {
              "name": "Oda servisi",
              "icon": "clean"
            },
            {
              "name": "Tesis genelinde Wi-Fi",
              "icon": "wifi"
            },
            {
              "name": "Restoran",
              "icon": "food_and_drink"
            },
            {
              "name": "Ücretsiz otopark",
              "icon": "parking_sign"
            },
            {
              "name": "Aile odaları",
              "icon": "family"
            },
            {
              "name": "Ücretsiz Wi-Fi",
              "icon": "wifi"
            }
          ],
          "name": "En Popüler Olanaklar",
          "type": "popular"
        },
        "min_room_distribution": {
          "children": [],
          "adults": 1
        },
        "rooms": {
          "1330912": {
            "description": "Bu klimalı tek kişilik odada düz ekran kablolu TV, özel banyo ve balkon bulunur.",
            "photos": [
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/655740243.jpg?k=a5c1b0251ea17273b4bc3ec2cae8d9805160f7da14e9ec6603f3cfe7502ce13b&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/655741944.jpg?k=55f6de8b75148800e3d5a2b2b267c3c38a9ed07a89e0788c5a98d46686540ae0&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/558156273.jpg?k=c977274e3b89b8b1e4fd166b7bfbaef505ba70a4924cd1201c53e2809eee1e6f&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/558156312.jpg?k=159b422d37ec96e6443ba2dd01d8ec08131804b42badcf9c658b3e7f57525d1c&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/655740212.jpg?k=9c4aca8347ce040dbb3baae081fb31cadc2ef3914e1a6cc6b4cffc236529eee0&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/655769462.jpg?k=3046136189bc79fb0b2fbf7a1ec442acf4dd498a979a06de00bf0066ebffdeaa&o="
              },
              {
                "url_max750": "https://cf.bstatic.com/xdata/images/hotel/max750/553019000.jpg?k=582d34273e93e3ff6ed4fb767ebcdaa523d1dae4458c4f5698b96c5cdc5ac010&o="
              }
            ]
          }
        },
        "block": [
          {
            "room_id": 1330912,
            "room_name": "Yandan Deniz Manzaralı Standart Tek Kişilik Oda",
            "room_surface_in_m2": 22,
            "max_occupancy": "1"
          }
        ]
      }
    }
    """;
}



