namespace task;

public class PhotoBook
{
    public int NumPages;


    public PhotoBook()
    {
        NumPages = 16;
    }

    public PhotoBook(int numPages)
    {
        NumPages = numPages;
    }
  

   public int GetNumberPages()
    {
        return NumPages;
    }

}
