using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "ToturialMission", menuName = "Chat/ToturialMission")]
public class ToturialMission : NPCData
{
    private void OnEnable()
    {
        // Create a sample dialogue tree
        dialogueTree = new List<DialogueNode>
        {
            new DialogueNode
            {
                dialogueId = "start",
                message = "Привет, новичок. Первое задание простое – нужно забрать один небольшой пакет. Координаты и фото прикрепляю.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "1"
            },
            new DialogueNode
            {
                dialogueId = "1",
                imageAttachment = Resources.Load<Texture2D>(MissionInfo.spriteRecords[0].assetPath),
                message = "Это изображение места, где находилась посылка.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "2"
            },
            new DialogueNode
            {
                dialogueId = "2",
                message = $"{MissionInfo.spriteRecords[0].objectPosition.x},{MissionInfo.spriteRecords[0].objectPosition.z}",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "3"
            },
            new DialogueNode
            {
                dialogueId = "3",
                message = "А это координаты местоположения, полученные с помощью GPS.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "4"
            },
            new DialogueNode
            {
                dialogueId = "4",
                message = "Так… А что там внутри? И кто вообще оставил этот пакет?",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "5"
            },
            new DialogueNode
            {
                dialogueId = "5",
                message = "Спокойно. Там ничего опасного – просто товар для работы. Кто оставил – не твоя забота. Главное, что место проверенное.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "6"
            },
            new DialogueNode
            {
                dialogueId = "6",
                message = "А если меня заметят? Там же могут быть камеры или другие люди…",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "7"
            },
            new DialogueNode
            {
                dialogueId = "7",
                message = "Камеры есть только по подходу в лес. Ты не первый, кто забирает там посылки. Действуй быстро – и никто даже не моргнёт.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "8"
            },
            new DialogueNode
            {
                dialogueId = "8",
                message = "Ладно… А если что-то пойдёт не так?",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "9",
                //customFunction = MyCustomFunction
            },
            //new DialogueNode
            //{
            //    dialogueId = "question1",
            //    message = "Как тебя зовут?",
            //    requiresInput = true,
            //    inputType = InputType.FreeForm,
            //    answerHint = "Hint: Input your name. can't change later",
            //    nextDialogueId = "9",
            //    sender = MessageSender.NPC,
            //    customFunction = SetCharacter
            //},
            new DialogueNode
            {
                dialogueId = "9",
                message = "Если что – пишешь мне.  Соблюдай инструкцию, и всё будет гладко.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "tutorial_mission",
            },
            new DialogueNode
            {
                dialogueId = "tutorial_mission",
                message = "Ты же хочешь заработать? Тогда вперёд. Время пошло.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                customFunction = StartTutorialMission,
                //nextDialogueId = "end",
            },

            //new DialogueNode
            //{
            //    dialogueId = "end",
            //    message = "ВОЗ?",
            //    sender = MessageSender.NPC,
            //    textEffect = TextEffect.Shake,
            //    customFunction = CallTutorialMission1
            //},
            //new DialogueNode
            //{
            //    dialogueId = "password_test",
            //    message = "Enter the password: 123",
            //    requiresInput = true,
            //    inputType = InputType.PredefinedAnswer,
            //    expectedAnswer = "123",
            //    answerHint = "Hint: It's a sequence of numbers",
            //    nextDialogueId = "image_test",
            //    sender = MessageSender.NPC,
            //},
            //new DialogueNode
            //{
            //    dialogueId = "image_test",
            //    message = "Here's a test image!",
            //    imageAttachment = dialogueImages[0], // Assign in Unity Inspector
            //    nextDialogueId = "end"
            //},
            //new DialogueNode
            //{
            //    dialogueId = "end",
            //    message = "Test complete!",
            //    textEffect = TextEffect.Shake
            //}
        };

        initialDialogue = dialogueTree[0];

    }

    private void StartTutorialMission()
    {
        Debug.Log("Start Mission");
        UIManager.Instance.HideChatUI();
        MissionManager.Instance.currentMission.missions.Add(new Mission("Tutorial_Mission", "Forest", TreasureType.yellow, MissionInfo.spriteRecords[0].objectPosition));
    }
    private void CallTutorialMission1()
    {

    }
}