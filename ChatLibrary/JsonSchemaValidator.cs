using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace GameLibrary;

public class JsonSchemaValidator
{

    public static JSchema MessageSchema = JSchema.Parse(@"
    {
        ""type"": ""object"",
        ""properties"": {
            ""Flags"": {
                ""type"": ""object"",
                ""properties"": {
                    ""ValidUsername"": {
                        ""type"": ""boolean"",
                        ""default"": false
                    },
                    ""InGame"": {
                        ""type"": ""boolean"",
                        ""default"": false
                    },
                    ""UsersTurn"": {
                        ""type"": ""boolean"",
                        ""default"": false
                    }
                },
                ""additionalProperties"": false
            },
            ""Data"": {
                ""type"": ""object"",
                ""properties"": {
                    ""Message"": {
                        ""type"": ""string"",
                        ""default"": """"
                    },
                    ""Username"": {
                        ""type"": ""string"",
                        ""default"": """"
                    },
                    ""Move"": {
                        ""type"": ""string"",
                        ""default"": """"
                    },
                    ""Board"": {
                        ""oneOf"": [
                            {
                                ""type"": ""null""
                            },
                            {
                                ""type"": ""object"",
                                ""properties"": {
                                    ""BoardList"": {
                                        ""type"": ""array"",
                                        ""minItems"": 64,
                                        ""maxItems"": 64,
                                        ""items"": {
                                            ""oneOf"": [
                                                {
                                                    ""type"": ""null""
                                                },
                                                {
                                                    ""type"": ""object"",
                                                    ""properties"": {
                                                        ""type"": {
                                                            ""type"": ""string"",
                                                            ""enum"": [
                                                                ""Pawn"",
                                                                ""Rook"",
                                                                ""Knight"",
                                                                ""Bishop"",
                                                                ""Queen"",
                                                                ""King""
                                                            ]
                                                        },
                                                        ""color"": {
                                                            ""type"": ""string"",
                                                            ""enum"": [
                                                                ""White"",
                                                                ""Black""
                                                            ]
                                                        }
                                                    },
                                                    ""required"": [
                                                        ""type"",
                                                        ""color""
                                                    ],
                                                    ""additionalProperties"": false
                                                }
                                            ]
                                        }
                                    }
                                },
                                ""required"": [""BoardList""],
                                ""additionalProperties"": false
                            }
                        ]
                    }
                },
                ""additionalProperties"": false
            }
        },
        ""required"": [""Flags"", ""Data""],
        ""additionalProperties"": false
    }");


    public static (bool success, string errors) Validate(string json)
    {
        bool success = true;
        StringBuilder errs = new StringBuilder();
        try
        {
            JObject jobj = JObject.Parse(json);
            if (!jobj.IsValid(MessageSchema, out IList<ValidationError> errorMessages))
            {
                success = false;
                foreach (var error in errorMessages)
                {
                    errs.AppendLine($"Error: {error.Message} at: {error.Path}");
                }
            }

            return (success, errs.ToString());
        }
        catch (Exception e)
        {
            return (false, "Invalid JSON: {ex.Message}");
        }
    }
}