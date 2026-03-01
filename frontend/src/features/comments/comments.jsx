import css from "@features/comments/comments.module.css"
import Comment from "@features/comments/comment.jsx";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";

const Comments = ({recipe, onChange}) => {
  const isLoggedIn = useSelector((state) => state[AUTH_SLICE].isLoggedIn)

  return (
    <div className={css.comments}>
      {recipe.comments.map((comment) => (
        <Comment recipeId={recipe.id} comment={comment} key={comment.id} onChange={() => onChange()}/>
      ))}
      {isLoggedIn && (
        <Comment recipeId={recipe.id} onChange={() => onChange()}/>
      )}
    </div>
  )
}

export default Comments
