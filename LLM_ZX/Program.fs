open System

module Program = 

    //vse musi byt v try-with bloku

   
    let private printCurrentTime () =
        let currentTime = DateTime.Now.ToString("HH:mm:ss:fff")
        printfn "Current time: %s" currentTime    
    
    printCurrentTime () 
    printfn "%s" <| String.replicate 50 "*"
    printfn "!!!!!!!!!!!! LLMs have not been tested with GPUs !!!!!!!!!!!!"
    printfn "%s" <| String.replicate 50 "*"
    printfn "Prompt: %s" NeuralNetworks.Settings.prompt
    printfn "%s" <| String.replicate 50 "*"
    printfn "Enhanced GPT-2 with GPT-3 and GPT-4-like features with normal fine-tuning" 
    NeuralNetworks.Transformer_TorchSharp4Batch.main()
    printfn "%s" <| String.replicate 50 "*"
    printfn "Enhanced GPT-2 with GPT-3 and GPT-4-like features with LoRA fine-tuning" 
    NeuralNetworks.Transformer_TorchSharp4LoRA.main()
    printfn "%s" <| String.replicate 50 "*"   

    (*
    [1 .. 1000]
    |> List.iter
        (fun _
            ->
            NeuralNetworks.Transformer_TorchSharp4.main()
        )
    *)

    printCurrentTime ()
    Console.ReadLine () |> ignore<string>
    