import {useDispatch} from 'react-redux'
import {useForm} from "@tanstack/react-form";
import FormField from "@components/form-field.jsx";
import {getErrorEmail, getErrorEndsWith, getErrorMinLength} from "@utils/validators.js";
import {setToken} from '@features/auth/slice'
import {URL_AUTH_LOGIN} from "@utils/urls.js";
import useFetch from "@/hooks/use-fetch.js";
import {LS_KEY_TOKEN} from "@features/auth/user-loader.jsx";
import Button from "@components/button.jsx";
import css from "@features/auth/form.module.css"


const FIELD_NAMES = {
  email: 'email',
  password: 'password',
}

const Login = () => {
  const doFetch = useFetch();
  const dispatch = useDispatch()
  const form = useForm({
    defaultValues: {
      [FIELD_NAMES.email]: '',
      [FIELD_NAMES.password]: '',
    },
    onSubmit: async ({value}) => {
      await doLogin(value)
    },
  })

  const doLogin = async (values) => {
    const response = await doFetch(
      URL_AUTH_LOGIN,
      {method: 'POST', values},
    )

    if (response?.data?.token) {
      localStorage.setItem(LS_KEY_TOKEN, response.data.token);
      dispatch(setToken(response.data.token))
    }
  }

  return (
    <>
      <h1 className={css.title}>Login</h1>
      <form
        onSubmit={(event) => {
          event.preventDefault()
          event.stopPropagation()
          form.handleSubmit()
        }}
      >
        <form.Field
          name={FIELD_NAMES.email}
          validators={{
            onChange: ({value}) => {
              const emailError = getErrorEmail(value);
              if (emailError) {
                return emailError
              }
              const endsWithError = getErrorEndsWith(value, '@algebra.hr')
              if (endsWithError) {
                return endsWithError
              }
            },
          }}
          children={(field) => (
            <FormField
              label="Email"
              field={field}
            />
          )}
        />
        <form.Field
          name={FIELD_NAMES.password}
          validators={{
            onChange: ({value}) => getErrorMinLength(value, 3),
          }}
          children={(field) => (
            <FormField
              label="Password"
              field={field}
              type="password"
            />
          )}
        />
        <form.Subscribe
          selector={(state) => [state.canSubmit, state.isSubmitting]}
          children={([canSubmit, isSubmitting]) => (
            <Button type="submit" disabled={!canSubmit} loading={isSubmitting} color='primary'>
              Login
            </Button>
          )}
        />
      </form>
    </>
  )
}

export default Login
