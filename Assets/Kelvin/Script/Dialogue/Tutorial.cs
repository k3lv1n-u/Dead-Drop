using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Tutorial", menuName = "Chat/Tutorial")]
public class Tutorial : NPCData
{
    private void OnEnable()
    {
        // Create a sample dialogue tree
        dialogueTree = new List<DialogueNode>
        {
            new DialogueNode
            {
                dialogueId = "start",
                message = "Здравствуйте. К сожалению, вакансия Сборщик ручек на дому уже занята, но!",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "1"
            },
            new DialogueNode
            {
                dialogueId = "1",
                message = "Хочу Вам предложить работу, которая принесёт много денег. Мы занимаемся распространением препаратов. Нам нужны курьеры которые будут прятать их клиентам.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "2"
            },
            new DialogueNode
            {
                dialogueId = "2",
                message = "А что мне надо будет делать?",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "3"
            },
            new DialogueNode
            {
                dialogueId = "3",
                message = "Большинство наших клиентов не имеют возможности посещать наш магазин и поэтому мы организуем доставку для них.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "4"
            },
            new DialogueNode
            {
                dialogueId = "4",
                message = "то точно не криминал? Я очень переживаю за это.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "5"
            },
            new DialogueNode
            {
                dialogueId = "5",
                message = "Нет. Не криминал. Если делать всё правильно. Вам нужно будет забрать товар, расфасовать на более мелкий вес и разложить в разных частях города. Там наши клиенты заберут товар. Для того, чтобы начать работу, Вам необходимо купить ювелирные весы, зип пакеты и изоленту.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "6"
            },
            new DialogueNode
            {
                dialogueId = "6",
                message = "А где надо будет забрать товар?",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "7"
            },
            new DialogueNode
            {
                dialogueId = "7",
                message = "Обычно это лес или лесополоса вблизи города. Это абсолютно безопасно и легально.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "8"
            },
            new DialogueNode
            {
                dialogueId = "8",
                message = "Меня всё устраивает.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.User,
                nextDialogueId = "question1",
                //customFunction = MyCustomFunction
            },
            new DialogueNode
            {
                dialogueId = "question1",
                message = "Как тебя зовут?",
                requiresInput = true,
                inputType = InputType.FreeForm,
                answerHint = "Hint: Input your name. can't change later",
                nextDialogueId = "9",
                sender = MessageSender.NPC,
                customFunction = SetCharacter
            },
            new DialogueNode
            {
                dialogueId = "9",
                message = $"добро пожаловать в нашу группу!",
                textEffect = TextEffect.None,
                sender = MessageSender.NPC,
                nextDialogueId = "tutorial_mission",
            },
            new DialogueNode
            {
                dialogueId = "tutorial_mission",
                message = $"Кто-то отправит вам сообщение о миссии.",
                textEffect = TextEffect.Typewriter,
                sender = MessageSender.NPC,
                nextDialogueId = "end",
            },

            new DialogueNode
            {
                dialogueId = "end",
                message = "ВОЗ?",
                sender = MessageSender.NPC,
                textEffect = TextEffect.Shake,
                customFunction = CallTutorialMission1
            },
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

    private void SetCharacter()
    {
        Debug.Log("Custom function called!");
        GameManager.Instance.CurrentUser = new UserInfo(ChatManager.Instance.chatPanelUI.inputField.text);
        GameManager.Instance.CurrentUser.RestoreAll();
        GameManager.Instance.UserInterface.Initialize(GameManager.Instance.CurrentUser);
        UIManager.Instance.HidePhoneUI();
        UIManager.Instance.HideChatUI();
        bl_SceneLoaderManager.LoadScene("CharacterCustomization",LoadSceneMode.Additive);
        //SceneManager.LoadSceneAsync("CharacterCustomization", LoadSceneMode.Additive);
        // Your function logic here
    }
    private void CallTutorialMission1()
    {
        MissionManager.Instance.TutorialMission();
    }
}