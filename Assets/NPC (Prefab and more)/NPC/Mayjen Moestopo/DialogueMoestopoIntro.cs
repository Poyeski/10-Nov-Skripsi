//using UnityEngine;

//[CreateAssetMenu(fileName = "Dialogue_MoestopoIntro", menuName = "Dialogue/Moestopo Intro")]
//public class Dialogue_MoestopoIntro : DialogueData
//{
//    private void OnEnable()
//    {
//        dialogueLines.Clear();
//        dialogueOptions.Clear();

//        // --- Default Intro Dialogue ---
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Akhirnya kau datang juga."));
//        dialogueLines.Add(new DialogueLine("Bayu", "...."));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Sebagaimana yang kau ketahui, jendral2 di sini marah karena kau membunuh Mallaby..."));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "...Dan pastinya Sekutu akan membalas dendam"));
//        dialogueLines.Add(new DialogueLine("Bayu", "Seranganku meleset, dan aku tidak sengaja...."));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Ketidaksengajaanmu itu berakibat fatal bagi rakyat Surabaya, tahu tidak?!!"));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Lagipula, anggap aja kau berhasil membunuh Kolonel Bosch atau siapalah itu. Kau pikir, sekutu dan rakyat surabaya yang ada di depan markas sekutu akan diam saja?"));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Tentunya tidak, hal yang sama pasti akan terjadi, mobil Mallaby itu tetap akan meledak karena chaosnya situasi saat itu!"));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Sebagai bentuk pertanggung jawabanmu, Aku ingin agar kamu ikut serta dalam membantu pertahanan Surabaya apabila sekutu berencana untuk menyerang kota ini"));
//        dialogueLines.Add(new DialogueLine("Bayu", "Baiklah, akan aku lakukan"));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Bagus."));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Aku dengar-dengar, kemampuanmu itu lumayan hebat. jangan sampai kecewakan kami!"));
//        dialogueLines.Add(new DialogueLine("Mayjen Moestopo", "Baiklah, cukup basa-basinya, apakah kau sudah siap?"));

//        // --- Dialogue Options ---
//        DialogueOption siapOption = new DialogueOption("Siap");
//        siapOption.playerResponse = "Saya sudah siap";
//        siapOption.npcResponse = "Bagus. Kutunggu kabar baik dari mu!";
//        siapOption.questToGive = "Pertahankan Jembatan Merah"; // contoh quest
//        dialogueOptions.Add(siapOption);

//        DialogueOption tundaOption = new DialogueOption("Tunggu Sebentar");
//        tundaOption.playerResponse = "Sebentar, ada yang harus saya siapkan";
//        tundaOption.npcResponse = "Baiklah. Bergegaslah!";
//        dialogueOptions.Add(tundaOption);

//        // --- Quest States ---
//        questInProgressDialogue.Clear();
//        questInProgressDialogue.Add(new DialogueLine("Mayjen Moestopo", "TKR akan menunggu kabar baikmu!"));

//        questCompletedDialogue.Clear();
//        questCompletedDialogue.Add(new DialogueLine("Mayjen Moestopo", "Kerja bagus!"));
//        questCompletedDialogue.Add(new DialogueLine("Mayjen Moestopo", "Dengan ini, kita bisa mempertahankan Surabaya!"));
//    }
//}
