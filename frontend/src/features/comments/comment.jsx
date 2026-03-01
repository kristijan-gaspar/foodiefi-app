import {useForm} from "@tanstack/react-form";
import FormField from "@components/form-field.jsx";
import {getErrorMinLength} from "@utils/validators.js";
import useFetch from "@/hooks/use-fetch.js";
import {URL_RECIPE_COMMENT, URL_USER} from "@utils/urls.js";
import Button from "@components/button.jsx";
import css from "@features/comments/comments.module.css"
import {useEffect, useState} from "react";
import {useSelector} from "react-redux";
import {AUTH_SLICE} from "@utils/slices.js";

const FIELD_NAMES = {
  text: 'text',
}

const INITIAL_STATE_RECIPE = {};

const Comment = ({comment = {}, recipeId, onChange}) => {
  const doFetch = useFetch();
  const userId = useSelector((state) => state[AUTH_SLICE].user.id)

  const [isLoading, setIsLoading] = useState(false);


  const deleteComment = async () => {
    setIsLoading(true)
    const response = await doFetch(
      `${URL_RECIPE_COMMENT}?commentId=${comment.id}`,
      {method: 'DELETE'}
    );
    if (response?.success && typeof onChange === 'function') {
      onChange(response.data)
    }
    setIsLoading(false)
  }

  const form = useForm({
    defaultValues: {
      [FIELD_NAMES.text]: comment.text || '',
    }, onSubmit: async ({value}) => {
      const response = await doFetch(
        `${URL_RECIPE_COMMENT}?recipeId=${recipeId}`,
        {
          method: 'POST', values: value
        })

      if (response?.success && typeof onChange === 'function') {
        onChange(response.data)
      }
    },
  })

  return (
    <div className={css.comment}>
      <h4 className={css.title}>
        {comment.authorUsername ? (
          <>
            {comment.authorUsername}
            <em>{comment.createdAt}</em>
          </>
        ) : 'New Comment'}
      </h4>
      {comment.text ? (
        <>
          <p>
            {comment.text}
          </p>
          {comment.authorId === userId && (
            <Button
              className={css.deleteBtn}
              loading={isLoading}
              onClick={() => deleteComment()}
            >Delete</Button>
          )}
        </>
      ) : (
        <form
          onSubmit={(event) => {
            event.preventDefault()
            event.stopPropagation()
            form.handleSubmit()
          }}
        >
          <form.Field
            name={FIELD_NAMES.text}
            validators={{
              onChange: ({value}) => getErrorMinLength(value, 3),
            }}
            children={(field) => (<FormField
              label="Comment"
              type="textarea"
              field={field}
            />)}
          />
          <form.Subscribe
            selector={(state) => [state.canSubmit, state.isSubmitting]}
            children={([canSubmit, isSubmitting]) => (
              <Button type="submit" disabled={!canSubmit} loading={isSubmitting || isLoading}
                      color='primary'>
                Save
              </Button>)}
          />
        </form>
      )}
    </div>)
}

export default Comment
