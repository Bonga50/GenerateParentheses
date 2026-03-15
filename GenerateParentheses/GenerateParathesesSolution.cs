namespace GenerateParentheses
{
    public class GenerateParathesesSolution
    {
        public IList<string> GenerateParenthesis(int n)
        {
            int numOfOpenParentheses = 0;
            int numOfCloseParentheses = 0;

            var root = new TreeNode<string>("(");
            List<string> res = new List<string>();
            var result = MakeBrackets( n-1,n, root, res);
            return result;
        }

        public bool isVaidParentheses(string s)
        {
            Stack<string> brackets = new Stack<string>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(')
                {
                    brackets.Push("(");
                }
                else
                {
                    if (brackets.TryPeek(out string top) && top == "(")
                    {
                        brackets.Pop();
                    }
                    else
                    {
                        return false;
                    }
                }

            }

            return true;
        }

        public List<string> MakeBrackets( int openBracket,int closedBracket, TreeNode<string> current, List<string> result)
        {

            if (openBracket == 0 && closedBracket == 0)
            {
                if (isVaidParentheses(current.Value))
                {
                    result.Add(current.Value);
                }
                
                return result;
            }

            var open = new TreeNode<string>(current.Value + "(");
            var close = new TreeNode<string>(current.Value + ")");

            current.AddChild(open);
            current.AddChild(close);
          
            if (openBracket > 0)
            {
                MakeBrackets(openBracket - 1, closedBracket, open, result);
            }
            if (closedBracket>0)
            {
                MakeBrackets(openBracket, closedBracket - 1, close, result);
            }
            
            return result;

        }

        public class TreeNode<T>
        {
            public T Value { get; set; }
            public List<TreeNode<T>> Children { get; } = new List<TreeNode<T>>();

            public TreeNode(T value)
            {
                Value = value;
            }

            public void AddChild(TreeNode<T> child)
            {
                Children.Add(child);
            }
        }
    }
}
